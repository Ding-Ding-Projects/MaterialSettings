"""Build the phone edition from the same compiled documents as the offline reader."""
import json
import os
from pathlib import Path
from html.parser import HTMLParser
from xml.sax.saxutils import escape
from urllib.parse import unquote

from pypdf import PdfReader
from reportlab.lib.colors import HexColor
from reportlab.lib.styles import ParagraphStyle
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen.canvas import Canvas
from reportlab.platypus import Paragraph

ROOT = Path(__file__).resolve().parents[1]
DATA = json.loads((ROOT / "artifacts/guide.json").read_text(encoding="utf-8-sig"))
TARGET = ROOT / "artifacts/MaterialSettings-Guide.pdf"
W, H, P = 360, 640, 24
DARK, GREEN, LIGHT, GREY, PAPER = "#152F29", "#126446", "#D5F1E2", "#43574F", "#FBFDFB"
FONTS = Path(os.environ["WINDIR"]) / "Fonts"
for alias, name in [("Body", "segoeui.ttf"), ("Bold", "seguisb.ttf"), ("Chinese", "msjh.ttc")]:
    pdfmetrics.registerFont(TTFont(alias, str(FONTS / name), subfontIndex=0))


class Blocks(HTMLParser):
    """Read the compiler's restricted Markdown HTML without dropping link text."""

    def __init__(self):
        super().__init__()
        self.rows = []
        self.segments = []
        self.current = "p"

    def flush(self):
        value = "".join(self.segments).strip()
        if value:
            self.rows.append((self.current, value))
        self.segments.clear()

    def handle_starttag(self, tag, attrs):
        if tag in {"p", "li", "h1", "h2", "h3", "h4", "pre", "tr"}:
            self.flush()
            self.current = tag
        elif tag == "a":
            target = dict(attrs).get("href", "")
            if target.startswith("#article/"):
                target = "#doc-" + unquote(target[9:])
            elif not target.startswith("https://"):
                raise ValueError("Unreviewed link type")
            self.segments.append('<a color="' + GREEN + '" href="' + escape(target) + '"><u>')
        elif tag == "br":
            self.segments.append("<br/>")
        elif tag in {"th", "td"} and self.segments:
            self.segments.append("  /  ")

    def handle_data(self, data):
        self.segments.append(escape(data))

    def handle_endtag(self, tag):
        if tag == "a":
            self.segments.append("</u></a>")
        elif tag in {"p", "li", "h1", "h2", "h3", "h4", "pre", "tr"}:
            self.flush()


class Guide:
    def __init__(self):
        self.canvas = Canvas(str(TARGET), pagesize=(W, H), pageCompression=1)
        self.canvas.setTitle("Material Settings | Field guide")
        self.canvas.setAuthor("Ding Ding Projects")
        self.destinations = set()
        self.parent = "contents"
        self.section = "Field guide"
        self.y = 0
        self.count = 0

    def label(self, x, y, text, font="Body", size=11, color=GREY):
        self.canvas.setFillColor(HexColor(color))
        self.canvas.setFont(font, size)
        self.canvas.drawString(x, y, text)

    def mark(self, x, y):
        c = self.canvas
        c.setStrokeColor(HexColor(GREEN))
        c.setFillColor(HexColor(GREEN))
        c.setLineWidth(1.7)
        for i, delta in enumerate([13, 4, 10]):
            c.line(x, y-i*6, x+19, y-i*6)
            c.roundRect(x+delta, y-i*6-2.4, 4.8, 4.8, 1, fill=1, stroke=0)

    def page(self, anchor=None, title=None, level=0):
        c = self.canvas
        if self.count:
            c.showPage()
        self.count += 1
        if anchor is not None:
            if anchor in self.destinations:
                raise ValueError("Duplicate PDF destination")
            self.destinations.add(anchor)
            c.bookmarkPage(anchor)
            if title:
                c.addOutlineEntry(title, anchor, level=level, closed=level == 0)
        c.setFillColor(HexColor(PAPER))
        c.rect(0, 0, W, H, fill=1, stroke=0)
        self.mark(P, H-24)
        self.label(P+28, H-34, "Material Settings", "Bold", 12, DARK)
        self.label(W-85, H-34, "v" + DATA["version"], "Body", 10, GREEN)
        c.setStrokeColor(HexColor("#CEDFD7"))
        c.setLineWidth(.7)
        c.line(P, H-50, W-P, H-50)
        c.line(P, 46, W-P, 46)
        self.label(P, 22, "Contents", "Bold", 12, GREEN)
        c.linkRect("", "contents", (12, 5, 102, 44), relative=0, thickness=0)
        if self.parent != "contents":
            self.label(126, 22, "Back to section", "Bold", 11, GREEN)
            c.linkRect("", self.parent, (112, 5, 262, 44), relative=0, thickness=0)
        self.label(W-45, 22, str(self.count), "Body", 11, GREY)
        self.y = H-66

    def paragraph(self, value, size=13, font="Body", color=DARK, gap=10, markup=False):
        if not value:
            return
        if any(ord(ch) > 0x2FFF for ch in value):
            font = "Chinese"
        style = ParagraphStyle("body", fontName=font, fontSize=size, leading=size*1.39,
                               textColor=HexColor(color), wordWrap="CJK" if font == "Chinese" else None,
                               splitLongWords=True, allowOrphans=False, allowWidows=False)
        p = Paragraph(value if markup else escape(value),style)
        width = W-2*P
        _, height = p.wrap(width, 10000)
        if self.y-height < 58:
            self.page()
        if height > H-128:
            parts = p.split(width, H-128)
            if len(parts) < 2:
                raise ValueError("An article paragraph cannot be laid out")
            for index, part in enumerate(parts):
                if index:
                    self.page()
                _, h = part.wrap(width, H-128)
                if self.y-h < 50:
                    raise ValueError("Article overflow")
                part.drawOn(self.canvas,P,self.y-h)
                self.y -= h+gap
            return
        p.drawOn(self.canvas, P, self.y-height)
        self.y -= height+gap

    def row(self, name, anchor, number=None):
        if self.y < 92:
            self.page()
            self.paragraph(self.section,17,"Bold",GREEN,8)
        size = 12
        while size > 9 and pdfmetrics.stringWidth(name,"Bold",size)>W-P*2-48:
            size -= .5
        if pdfmetrics.stringWidth(name,"Bold",size)>W-P*2-44:
            raise ValueError("Long contents label: " + name)
        self.canvas.setFillColor(HexColor("#EDF5F0"))
        self.canvas.roundRect(P,self.y-29,W-P*2,29,7,stroke=0,fill=1)
        self.label(P+9,self.y-19,name,"Bold",size,DARK)
        self.label(W-P-28,self.y-19,str(number) if number is not None else ">","Bold",11,GREEN)
        self.canvas.linkRect("",anchor,(P,self.y-30,W-P,self.y),relative=0,thickness=0)
        self.y -= 33

    def render(self):
        self.page("contents","Contents")
        self.paragraph("Settings field guide",25,"Bold",GREEN,4)
        self.paragraph("Windows 11   /   English + 廣東話",12,"Chinese",GREY,5)
        self.paragraph("Updated " + DATA["updated"],10,"Body",GREY,14)
        groups=DATA["categories"]
        for group in groups:
            count=sum(p["categoryId"]==group["id"] for p in DATA["pages"])
            self.row(group["title"],"group-"+group["id"],count)
        self.row("Articles and wiki","articles",len(DATA["articles"]))
        for group in groups:
            self.parent = "contents"
            self.section = group["title"]
            anchor = "group-"+group["id"]
            self.page(anchor,self.section)
            self.paragraph(self.section,23,"Bold",GREEN,3)
            self.paragraph(group["cantonese"],14,"Chinese",GREY,15)
            pages=[p for p in DATA["pages"] if p["categoryId"]==group["id"]]
            for page in pages:
                self.row(page["title"],"task-"+page["id"])
            self.parent=anchor
            for page in pages:
                self.page("task-"+page["id"],page["title"],1)
                self.paragraph(self.section,11,"Bold",GREEN,5)
                self.paragraph(page["title"],21,"Bold",DARK,4)
                self.paragraph(page["cantonese"],13,"Chinese",GREEN,14)
                self.paragraph(page["task"],15,"Bold",DARK,5)
                self.paragraph(page["steps"],13,"Body",DARK,8)
                self.paragraph(page["caveat"],12,"Body",GREY,17)
                self.paragraph(page["taskCantonese"],14,"Chinese",GREEN,5)
                self.paragraph(page["stepsCantonese"],13,"Chinese",DARK,8)
                self.paragraph(page["caveatCantonese"],12,"Chinese",GREY,14)
                parent=page.get("parentId")
                if parent:
                    self.row("Parent setting","task-"+parent)
        self.parent="contents"
        self.section="Articles and wiki"
        self.page("articles", self.section)
        self.paragraph(self.section,22,"Bold",GREEN)
        for article in DATA["articles"]:
            self.row(article["title"],"doc-"+article["id"])
        self.parent="articles"
        for article in DATA["articles"]:
            self.page("doc-"+article["id"],article["title"],1)
            blocks=Blocks()
            blocks.feed(article["html"])
            blocks.flush()
            for kind, body in blocks.rows:
                if kind.startswith("h"):
                    self.paragraph(body,20 if kind=="h1" else 15,"Bold",GREEN,8,True)
                else:
                    self.paragraph(("•  " if kind=="li" else "")+body,12.5,"Body",DARK,10,True)
        self.canvas.save()


def verify():
    pdf=PdfReader(TARGET)
    linked=set()
    objects={p.indirect_reference.idnum for p in pdf.pages}
    for page in pdf.pages:
        if tuple(map(float,(page.mediabox.width,page.mediabox.height)))!=(W,H):
            raise ValueError("Unexpected page dimensions")
        for ref in page.get("/Annots",[]):
            link=ref.get_object()
            dest=link.get("/Dest")
            if dest:
                if dest[0].idnum not in objects:
                    raise ValueError("Broken internal destination")
                linked.add(dest[0].idnum)
    outlines=[item for items in pdf.outline if isinstance(items,list) for item in items]
    expected=len(DATA["articles"])+len(DATA["pages"])
    if len(outlines)!=expected or not all(item.page.idnum in linked for item in outlines):
        raise ValueError("Missing article, task or internal link")
    print(f"Verified PDF: {len(pdf.pages)} pages at {W} x {H} pt, {expected} tasks and articles, {len(linked)} internal targets.")


if __name__=="__main__":
    Guide().render()
    verify()
