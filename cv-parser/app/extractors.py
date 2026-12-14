from __future__ import annotations

from io import BytesIO
from pathlib import Path

import fitz
from docx import Document as DocxDocument


def extract_pdf_text(content: bytes) -> str:
    """Extract selectable text from a PDF. Scanned/image-only PDFs need OCR (not included yet)."""
    try:
        with fitz.open(stream=content, filetype="pdf") as document:
            if document.is_encrypted:
                raise ValueError("The PDF is password-protected. Upload an unlocked PDF.")

            if document.page_count == 0:
                raise ValueError("The PDF does not contain any pages.")

            if document.page_count > 40:
                raise ValueError("The PDF is too long. Please upload a CV with no more than 40 pages.")

            parts = [page.get_text("text") for page in document]
    except ValueError:
        raise
    except Exception as exc:
        raise ValueError("The PDF could not be opened. Please check that it is a valid PDF file.") from exc

    return "\n".join(parts).strip()


def extract_docx_text(content: bytes) -> str:
    """Extract paragraphs and table cells from a DOCX file."""
    try:
        document = DocxDocument(BytesIO(content))
    except Exception as exc:
        raise ValueError("The DOCX file could not be opened. Please check that it is a valid Word document.") from exc

    parts: list[str] = []

    for paragraph in document.paragraphs:
        value = paragraph.text.strip()
        if value:
            parts.append(value)

    for table in document.tables:
        for row in table.rows:
            cells = [cell.text.strip() for cell in row.cells if cell.text.strip()]
            if cells:
                parts.append(" | ".join(cells))

    return "\n".join(parts).strip()


def extract_resume_text(filename: str, content: bytes) -> str:
    """Validate the extension and basic file signature before extracting text."""
    extension = Path(filename or "").suffix.lower()

    if extension == ".pdf":
        if not content.startswith(b"%PDF-"):
            raise ValueError("The uploaded file does not have a valid PDF signature.")
        text = extract_pdf_text(content)
    elif extension == ".docx":
        if not content.startswith(b"PK"):
            raise ValueError("The uploaded file does not have a valid DOCX signature.")
        text = extract_docx_text(content)
    else:
        raise ValueError("Unsupported file type. Please upload a PDF or DOCX CV.")

    if not text:
        raise ValueError(
            "No selectable text was found in this CV. Scanned/image-only PDFs are not supported yet."
        )

    return text
