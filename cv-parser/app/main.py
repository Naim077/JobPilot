from __future__ import annotations

import logging
import os
from pathlib import Path

from dotenv import load_dotenv

from fastapi import FastAPI, File, HTTPException, UploadFile
from starlette.concurrency import run_in_threadpool

from app.extractors import extract_resume_text
from app.gemini_client import extract_cv_with_gemini
from app.schemas import CvExtraction

# Resolve .env relative to the cv-parser project, not the caller's working directory.
# Existing process environment variables retain precedence over .env values.
ENV_FILE = Path(__file__).resolve().parents[1] / ".env"
load_dotenv(dotenv_path=ENV_FILE, override=False)

logging.basicConfig(level=os.getenv("LOG_LEVEL", "INFO"))
logger = logging.getLogger("jobpilot.cv_parser")

MAX_UPLOAD_BYTES = int(os.getenv("CV_PARSER_MAX_UPLOAD_MB", "25")) * 1024 * 1024
MAX_TEXT_CHARS = int(os.getenv("CV_PARSER_MAX_TEXT_CHARS", "50000"))
ALLOWED_EXTENSIONS = {".pdf", ".docx"}

app = FastAPI(
    title="JobPilot CV Parser",
    version="1.0.0",
    description="Extracts structured candidate information from PDF and DOCX CV files using Gemini.",
)


@app.get("/health")
async def health() -> dict[str, str]:
    return {"status": "healthy", "service": "jobpilot-cv-parser"}


@app.post("/api/v1/cv-parser/extract", response_model=CvExtraction)
async def extract_cv(file: UploadFile = File(...)) -> CvExtraction:
    filename = Path(file.filename or "").name
    extension = Path(filename).suffix.lower()

    if extension not in ALLOWED_EXTENSIONS:
        raise HTTPException(status_code=415, detail="Only PDF and DOCX CV files are supported.")

    content = await file.read(MAX_UPLOAD_BYTES + 1)
    await file.close()

    if not content:
        raise HTTPException(status_code=400, detail="The uploaded file is empty.")

    if len(content) > MAX_UPLOAD_BYTES:
        raise HTTPException(
            status_code=413,
            detail=f"CV exceeds the {MAX_UPLOAD_BYTES // (1024 * 1024)} MB upload limit.",
        )

    try:
        resume_text = extract_resume_text(filename, content)
    except ValueError as exc:
        raise HTTPException(status_code=422, detail=str(exc)) from exc

    # Avoid sending an unexpectedly large document to the model.
    resume_text = resume_text[:MAX_TEXT_CHARS]

    try:
        return await run_in_threadpool(extract_cv_with_gemini, resume_text)
    except RuntimeError as exc:
        message = str(exc)
        if "GEMINI_API_KEY" in message:
            logger.error("Gemini API key is not configured.")
            raise HTTPException(status_code=503, detail="CV parsing is not configured on the server.") from exc
        logger.exception("Gemini CV extraction failed.")
        raise HTTPException(status_code=502, detail="Gemini could not extract this CV. Please try again.") from exc
    except Exception as exc:
        # Do not log uploaded content or expose provider error payloads to the client.
        logger.exception("Unexpected CV parsing error.")
        raise HTTPException(status_code=502, detail="CV parsing failed. Please try again.") from exc
