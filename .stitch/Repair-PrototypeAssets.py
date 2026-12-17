"""Restore authentic assets in an exported Stitch review prototype.

Usage: python .stitch/Repair-PrototypeAssets.py INPUT.html OUTPUT.html
Keeps the original export intact, performs no network requests and needs no packages.
"""

import argparse
from html import escape
from html.parser import HTMLParser
from pathlib import Path
import re


ASSET_BASE = "https://biossoft-mereb-crm.s3.amazonaws.com/"
ASSETS = {
    "suzuki alto": "021e94fb4b6344d1a51a7fb7e287d68e.png",
    "suzuki swift": "12eea22e352e40bb81a30b9edd8ee3ec.png",
    "suzuki baleno": "e15af27e517849f187445db76ad812e7.png",
    "chevrolet tracker": "4c7d3a1205a4475388e29c5f3342e29b.png",
    "l rent a car": "a461724ec3fb4f16990fef225a527e0e.png",
}
VOID_ELEMENTS = {
    "area", "base", "br", "col", "embed", "hr", "img", "input", "link",
    "meta", "param", "source", "track", "wbr",
}
DARK_BACKGROUNDS = {"bg-on-surface", "bg-ink", "bg-[#151515]"}


def replace_attribute(tag, name, value):
    pattern = re.compile(
        rf"(?<![\w:-]){re.escape(name)}\s*=\s*(?:\"[^\"]*\"|'[^']*'|[^\s>]+)",
        re.IGNORECASE,
    )
    replacement = f'{name}="{escape(value, quote=True)}"'
    if pattern.search(tag):
        return pattern.sub(lambda _: replacement, tag, count=1)
    return re.sub(r"\s*/?>$", lambda end: f" {replacement}{end.group()}", tag)


def restore_catalogue_label(document):
    """Repair only the corrupted catalogue text link inside a nav element."""
    def repair_nav(nav_match):
        def repair_anchor(anchor_match):
            anchor = anchor_match.group()
            if not re.search(r'data-path=[\"\']cat[áa]logo[\"\']', anchor, re.I):
                return anchor
            if not re.search(r"<img\b", anchor, re.I):
                return anchor
            return re.sub(r"(?s)(<a\b[^>]*>).*?(</a>)", r"\1Catálogo\2", anchor)

        return re.sub(r"<a\b[^>]*>.*?</a>", repair_anchor, nav_match.group(), flags=re.I | re.S)

    return re.sub(r"<nav\b[^>]*>.*?</nav>", repair_nav, document, flags=re.I | re.S)


class ImageLocations(HTMLParser):
    def __init__(self, document):
        super().__init__(convert_charrefs=True)
        self.line_starts = [0]
        self.line_starts.extend(match.end() for match in re.finditer("\n", document))
        self.ancestors = []
        self.images = []
        self.feed(document)

    def handle_starttag(self, tag, attributes):
        attrs = dict(attributes)
        if tag == "img":
            line, column = self.getpos()
            start = self.line_starts[line - 1] + column
            dark_parent = any(token.split("/", 1)[0] in DARK_BACKGROUNDS
                              for _, classes in self.ancestors for token in classes.split())
            self.images.append((start, self.get_starttag_text(), attrs, dark_parent))
        if tag not in VOID_ELEMENTS:
            self.ancestors.append((tag, attrs.get("class", "")))

    def handle_startendtag(self, tag, attributes):
        self.handle_starttag(tag, attributes)
        if tag not in VOID_ELEMENTS:
            self.handle_endtag(tag)

    def handle_endtag(self, tag):
        for index in range(len(self.ancestors) - 1, -1, -1):
            if self.ancestors[index][0] == tag:
                del self.ancestors[index:]
                break


def repair_assets(document):
    document = restore_catalogue_label(document)
    images = ImageLocations(document).images
    replaced = 0
    for start, original, attrs, dark_parent in reversed(images):
        identity = next((name for name in ASSETS if name in attrs.get("alt", "").casefold()), None)
        if identity is None:
            continue
        repaired = replace_attribute(original, "src", ASSET_BASE + ASSETS[identity])
        if identity == "l rent a car" and not dark_parent:
            classes = attrs.get("class", "").split()
            if "bg-on-surface" not in classes:
                classes.extend(["bg-on-surface", "p-1.5", "rounded-md"])
            repaired = replace_attribute(repaired, "class", " ".join(classes))
        document = document[:start] + repaired + document[start + len(original):]
        replaced += 1

    unresolved = [attrs.get("alt", "(sin alt)") for _, _, attrs, _ in ImageLocations(document).images
                  if any(marker in attrs.get("src", "").casefold()
                         for marker in ("aida", "placeholder", "generated"))]
    if unresolved:
        raise ValueError("Unmapped generated images remain: " + ", ".join(unresolved))
    return document, replaced


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    if args.input.resolve() == args.output.resolve():
        parser.error("Use a different output path to preserve the original Stitch export.")
    document = args.input.read_bytes().decode("utf-8-sig")
    document, count = repair_assets(document)
    args.output.write_bytes(document.encode("utf-8"))
    print(f"Saved {args.output}: {count} authentic image references; no generated image placeholders.")


if __name__ == "__main__":
    main()
