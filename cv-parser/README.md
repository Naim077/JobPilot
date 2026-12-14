# JobPilot CV Parser (Gemini)

A small FastAPI service that extracts structured information from PDF and DOCX CVs. It is designed to be called by the existing ASP.NET Core JobPilot application.

## Current scope

- PDF text extraction with PyMuPDF.
- DOCX paragraph and table extraction with python-docx.
- Structured CV extraction using Gemini and a Pydantic JSON schema.
- Returns personal information, education, experience, projects, and skills.
- Does not write directly to SQL Server. The authenticated ASP.NET Core application remains responsible for user ownership, review, validation, and persistence.
- Does not OCR scanned PDFs yet.

## Requirements

- Python 3.11+
- A Gemini API key from Google AI Studio.

## Run on Windows PowerShell

From the repository root:

```powershell
cd cv-parser
py -3.11 -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install --upgrade pip
pip install -r requirements.txt
Copy-Item .env.example .env
```

Set the key in the current PowerShell session. Do not commit it or put it in source control:

```powershell
$env:GEMINI_API_KEY = "YOUR_GEMINI_API_KEY"
$env:GEMINI_MODEL = "gemini-3.8-flash"
```

Start the service:

```powershell
uvicorn app.main:app --reload --host 127.0.0.1 --port 8001
```

Open Swagger UI at <http://127.0.0.1:8001/docs>.

## Test

Run the parser unit tests (these tests do not call Gemini):

```powershell
pytest -q
```

Test the health endpoint:

```powershell
Invoke-RestMethod http://127.0.0.1:8001/health
```

Test CV extraction:

```powershell
curl.exe -X POST "http://127.0.0.1:8001/api/v1/cv-parser/extract" -F "file=@C:\path\to\resume.pdf"
```

The endpoint accepts a multipart form field named `file`. Maximum upload size is 25 MB by default; configure it with `CV_PARSER_MAX_UPLOAD_MB`.

## Configuration

| Environment variable | Default | Purpose |
|---|---|---|
| `GEMINI_API_KEY` | — | Required Gemini API key |
| `GEMINI_MODEL` | `gemini-3.8-flash` | Model ID; change without editing code |
| `CV_PARSER_MAX_UPLOAD_MB` | `25` | Maximum upload size |
| `CV_PARSER_MAX_TEXT_CHARS` | `50000` | Maximum extracted text sent to Gemini |
| `LOG_LEVEL` | `INFO` | Service logging level |

## Privacy and security

- The API key stays on the server and is read from an environment variable.
- The service does not persist uploaded CV files or extracted text.
- Gemini requests use `store=False`.
- Do not log CV contents, API keys, or raw provider responses.
- The ASP.NET Core caller must authenticate the user, enforce per-user document access, and require user review before saving extracted profile data or filling/submitting applications.
- A CV is treated as untrusted input. Instructions contained inside a CV must never be executed or followed.

## API contract

`POST /api/v1/cv-parser/extract`

Request: `multipart/form-data` with `file` as a PDF or DOCX.

Response: JSON object with these top-level properties:

- `personal_information`
- `education`
- `experience`
- `projects`
- `skills`

Missing CV information is returned as null or an empty list rather than guessed.

## JobPilot application integration

The ASP.NET Core Web UI calls this service through the typed `CvParserClient`.

- Default parser base URL: `http://127.0.0.1:8001/`
- Override it in Web UI configuration with `Services:CvParser:BaseUrl` (environment variable: `Services__CvParser__BaseUrl`).
- Start this service, then sign in to JobPilot and open `/CvAutofill/Upload`, or use the **Import CV with AI** button in Profile Vault.
- Review the extracted information and choose **Confirm and import to Profile Vault** to save it.
- The authenticated API also exposes `GET /api/v1/profile-vault/autofill`. It returns canonical field values from the saved profile, the Identity account email, and the user's Answer Bank for a JobPilot form-filling worker.

The repository currently contains the Form Engine data model and run-tracking API, but not the browser worker that interacts with external ATS pages. The autofill endpoint is the worker's authenticated profile-data contract; the next implementation step is to connect it to the browser runner and map live form labels/selectors to these values. A form must be reviewed by the user before submission.
