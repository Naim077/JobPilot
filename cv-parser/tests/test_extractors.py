from io import BytesIO

import fitz
import pytest
from docx import Document as DocxDocument

from app.extractors import extract_resume_text


def make_pdf() -> bytes:
    document = fitz.open()
    page = document.new_page()
    page.insert_text((72, 72), "Naim Hossain\nSoftware Engineer")
    content = document.tobytes()
    document.close()
    return content


def make_docx() -> bytes:
    document = DocxDocument()
    document.add_paragraph("Naim Hossain")
    document.add_paragraph("Software Engineer")
    buffer = BytesIO()
    document.save(buffer)
    return buffer.getvalue()


def test_extracts_pdf_text() -> None:
    text = extract_resume_text("resume.pdf", make_pdf())
    assert "Naim Hossain" in text
    assert "Software Engineer" in text


def test_extracts_docx_text() -> None:
    text = extract_resume_text("resume.docx", make_docx())
    assert "Naim Hossain" in text
    assert "Software Engineer" in text


def test_rejects_unsupported_extension() -> None:
    with pytest.raises(ValueError, match="Unsupported file type"):
        extract_resume_text("resume.txt", b"plain text")


def test_rejects_invalid_pdf_signature() -> None:
    with pytest.raises(ValueError, match="PDF signature"):
        extract_resume_text("resume.pdf", b"not a pdf")
