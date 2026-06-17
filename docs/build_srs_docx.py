"""Convert docs/SRS_Report.md to docs/SRS_Report.docx with basic formatting."""
from __future__ import annotations

import re
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Inches, Pt, RGBColor
from docx.oxml.ns import qn
from docx.oxml import OxmlElement

ROOT = Path(__file__).resolve().parent.parent
MD_PATH = ROOT / "docs" / "SRS_Report.md"
DOCX_PATH = ROOT / "docs" / "SRS_Report.docx"


def set_cell_shading(cell, fill: str) -> None:
    shading = OxmlElement("w:shd")
    shading.set(qn("w:fill"), fill)
    shading.set(qn("w:val"), "clear")
    cell._tc.get_or_add_tcPr().append(shading)


def parse_table_row(line: str) -> list[str]:
    line = line.strip().strip("|")
    return [c.strip() for c in line.split("|")]


def is_table_separator(line: str) -> bool:
    return bool(re.match(r"^\|[\s\-:|]+\|$", line.strip()))


def add_formatted_run(paragraph, text: str) -> None:
    parts = re.split(r"(\*\*[^*]+\*\*)", text)
    for part in parts:
        if part.startswith("**") and part.endswith("**"):
            run = paragraph.add_run(part[2:-2])
            run.bold = True
        elif part:
            paragraph.add_run(part)


def convert(md_text: str) -> Document:
    doc = Document()
    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(11)

    lines = md_text.splitlines()
    i = 0
    in_code = False

    while i < len(lines):
        line = lines[i]
        stripped = line.strip()

        if stripped.startswith("```"):
            in_code = not in_code
            i += 1
            continue

        if in_code:
            p = doc.add_paragraph()
            run = p.add_run(line)
            run.font.name = "Consolas"
            run.font.size = Pt(9)
            i += 1
            continue

        if not stripped:
            i += 1
            continue

        if stripped == "---":
            i += 1
            continue

        # Headings
        if stripped.startswith("#"):
            level = len(stripped) - len(stripped.lstrip("#"))
            text = stripped[level:].strip()
            doc.add_heading(text, level=min(level, 4))
            i += 1
            continue

        # Table
        if stripped.startswith("|") and i + 1 < len(lines) and is_table_separator(lines[i + 1]):
            headers = parse_table_row(stripped)
            i += 2
            rows: list[list[str]] = []
            while i < len(lines) and lines[i].strip().startswith("|"):
                if not is_table_separator(lines[i]):
                    rows.append(parse_table_row(lines[i]))
                i += 1
            table = doc.add_table(rows=1 + len(rows), cols=len(headers))
            table.style = "Table Grid"
            for col, h in enumerate(headers):
                cell = table.rows[0].cells[col]
                cell.text = h
                set_cell_shading(cell, "2E5090")
                for p in cell.paragraphs:
                    for r in p.runs:
                        r.bold = True
                        r.font.color.rgb = RGBColor(255, 255, 255)
            for r_idx, row in enumerate(rows):
                for c_idx, val in enumerate(row):
                    if c_idx < len(table.rows[r_idx + 1].cells):
                        table.rows[r_idx + 1].cells[c_idx].text = val
            doc.add_paragraph()
            continue

        # Bullet list
        if stripped.startswith("- ") or stripped.startswith("* "):
            p = doc.add_paragraph(style="List Bullet")
            add_formatted_run(p, stripped[2:])
            i += 1
            continue

        # Numbered list
        m = re.match(r"^(\d+)\.\s+(.*)", stripped)
        if m:
            p = doc.add_paragraph(style="List Number")
            add_formatted_run(p, m.group(2))
            i += 1
            continue

        # Italic end note
        if stripped.startswith("*") and stripped.endswith("*") and not stripped.startswith("**"):
            p = doc.add_paragraph()
            run = p.add_run(stripped.strip("*"))
            run.italic = True
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            i += 1
            continue

        # Regular paragraph
        p = doc.add_paragraph()
        add_formatted_run(p, stripped)
        i += 1

    return doc


def add_cover_page(doc: Document) -> None:
    """Insert cover page at beginning."""
    cover = doc.sections[0]
    # Prepend cover content by inserting at start
    body = doc.element.body
    children = list(body)

    cover_title = Document()
    t = cover_title.add_paragraph()
    t.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = t.add_run("Hong Kong Institute of Information Technology")
    r.font.size = Pt(14)

    t2 = cover_title.add_paragraph()
    t2.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r2 = t2.add_run("Higher Diploma in Software Engineering (IT114105)")
    r2.font.size = Pt(12)

    cover_title.add_paragraph()
    t3 = cover_title.add_paragraph()
    t3.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r3 = t3.add_run("Software Requirements Specification Report")
    r3.bold = True
    r3.font.size = Pt(22)
    r3.font.color.rgb = RGBColor(46, 80, 144)

    t4 = cover_title.add_paragraph()
    t4.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r4 = t4.add_run("Premium Living Furniture Co. Ltd.\nManagement System")
    r4.font.size = Pt(16)

    cover_title.add_paragraph()
    meta = [
        "Modules: ITP4915M, ITP4510, ITP4522, ITP4523M",
        "Academic Year: AY2025/26",
        "Document Version: 1.0",
        "Date: June 2026",
        "Project Group: [Group Number / Student Names]",
    ]
    for m in meta:
        p = cover_title.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.add_run(m).font.size = Pt(11)

    cover_title.add_page_break()

    # Insert cover elements at front
    for el in reversed(cover_title.element.body):
        body.insert(0, el)


def main() -> None:
    md_text = MD_PATH.read_text(encoding="utf-8")
    doc = convert(md_text)
    add_cover_page(doc)

  # Footer with page numbers
    section = doc.sections[0]
    footer = section.footer
    fp = footer.paragraphs[0] if footer.paragraphs else footer.add_paragraph()
    fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
    fp.add_run("Premium Living Furniture Co. Ltd. — SRS v1.0 — AY2025/26")

    doc.save(DOCX_PATH)
    print(f"Created: {DOCX_PATH}")


if __name__ == "__main__":
    main()
