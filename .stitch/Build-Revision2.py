"""Prepare review-only HTML from Stitch V2, preserving the current public hero."""
from __future__ import annotations

import html
import json
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parent.parent
DESIGNS = ROOT / ".stitch" / "designs"
SEED = json.loads((ROOT / "src/LRentACar.Web/Seed/catalogue.json").read_text(encoding="utf-8-sig"))
VEHICLES = {v["slug"]: v for v in SEED["vehicles"]}
SLUGS = ("suzuki-alto", "suzuki-swift", "suzuki-baleno")
PHOTO_URLS = {
    "suzuki-alto": "https://biossoft-mereb-crm.s3.amazonaws.com/021e94fb4b6344d1a51a7fb7e287d68e.png",
    "suzuki-swift": "https://biossoft-mereb-crm.s3.amazonaws.com/12eea22e352e40bb81a30b9edd8ee3ec.png",
    "suzuki-baleno": "https://biossoft-mereb-crm.s3.amazonaws.com/e15af27e517849f187445db76ad812e7.png",
}
CATEGORIES = {"sedan": "Sedán", "compacto": "Compacto"}

HEADER = '''<a class="v2-skip-link" href="#contenido">Saltar al contenido</a>
<header class="v2-current-header on-dark">
  <div class="v2-content-shell v2-header-row">
    <a href="#" class="v2-logo-link" aria-label="L Rent A Car, inicio"><img src="assets/logo.png" alt="" width="1774" height="887" fetchpriority="high" class="v2-current-logo" /></a>
    <nav class="v2-desktop-nav" aria-label="Navegación principal"><a href="#catalogo">Catálogo</a><a href="#" title="Referencia visual: Ubicaciones">Ubicaciones</a><a href="#" title="Referencia visual: Contacto">Contacto</a></nav>
    <details class="v2-mobile-nav"><summary><span>Menú</span><svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M4 6h16M4 12h16M4 18h16" /></svg></summary><nav aria-label="Navegación móvil"><a href="#catalogo">Catálogo</a><a href="#" title="Referencia visual: Ubicaciones">Ubicaciones</a><a href="#" title="Referencia visual: Contacto">Contacto</a></nav></details>
  </div>
</header>'''

HERO = '''<section class="v2-current-hero on-dark" aria-labelledby="hero-title">
  <div class="v2-content-shell v2-current-hero-grid">
    <div class="v2-current-hero-copy"><h1 id="hero-title">Tu próximo viaje empieza aquí.</h1><p>Encuentra el vehículo que va contigo. Explora nuestra flota y consulta tu tarifa.</p><a href="#catalogo" class="v2-current-hero-cta">Explorar vehículos</a></div>
    <div class="v2-current-hero-media"><img src="assets/hero-car.png" alt="Vehículo de L Rent A Car" width="1500" height="700" fetchpriority="high" /></div>
  </div>
</section>'''

CSS = '''
/* Review only: faithful existing header/hero; new Stitch showroom below. */
@font-face{font-family:Barlow;src:url("assets/Barlow-Regular.ttf") format("truetype");font-weight:400;font-style:normal;font-display:swap}
@font-face{font-family:"Barlow Condensed";src:url("assets/BarlowCondensed-Bold.ttf") format("truetype");font-weight:700;font-style:normal;font-display:swap}
html{scroll-padding-top:2rem}body{overflow-x:clip}button,input,select,textarea,summary,a{touch-action:manipulation}
button,input,select,textarea,summary,a{outline-offset:4px}button:focus-visible,input:focus-visible,select:focus-visible,textarea:focus-visible,summary:focus-visible,a:focus-visible{outline:2px solid #151515}
.on-dark :focus-visible{outline-color:#f4e500}
.v2-content-shell{width:100%;max-width:1280px;margin-inline:auto;padding-inline:20px;box-sizing:border-box}
.v2-skip-link{position:absolute;z-index:100;left:20px;top:8px;transform:translateY(-160%);background:#f4e500;color:#151515;padding:12px 16px;border-radius:8px}.v2-skip-link:focus{transform:none}
.v2-current-header{position:relative;background:#151515;color:#fff;border-bottom:1px solid rgb(255 255 255 / .1);font-family:Barlow,"Segoe UI",Arial,sans-serif}
.v2-header-row{min-height:96px;display:flex;align-items:center;justify-content:space-between;gap:20px}
.v2-logo-link{display:block;flex-shrink:0;border-radius:6px}.v2-logo-link:hover{opacity:.85}.v2-current-logo{height:80px;width:160px;object-fit:contain}
.v2-desktop-nav{display:none;align-items:center;gap:32px}.v2-desktop-nav a,.v2-mobile-nav nav a{min-height:44px;display:inline-flex;align-items:center;border-bottom:2px solid transparent;padding-inline:4px;font-size:16px;font-weight:600;color:rgb(255 255 255 / .8)}.v2-desktop-nav a:hover,.v2-mobile-nav nav a:hover{color:#fff;border-color:#f4e500}
.v2-mobile-nav{position:relative;flex-shrink:0}.v2-mobile-nav summary{display:flex;align-items:center;justify-content:space-between;gap:12px;min-height:44px;list-style:none;padding:12px 16px;border:1px solid rgb(255 255 255 / .3);border-radius:8px;font-size:14px;font-weight:600;cursor:pointer}.v2-mobile-nav summary::-webkit-details-marker{display:none}.v2-mobile-nav nav{position:absolute;right:0;top:100%;z-index:40;margin-top:12px;min-width:224px;display:flex;flex-direction:column;gap:4px;border:1px solid rgb(255 255 255 / .2);border-radius:12px;background:#151515;padding:12px;box-shadow:0 20px 25px -5px rgb(0 0 0 / .1)}.v2-mobile-nav nav a{padding-inline:12px}
.v2-current-hero{overflow:hidden;background:#151515;color:#fff;font-family:Barlow,"Segoe UI",Arial,sans-serif}
.v2-current-hero-grid{display:grid;align-items:center;gap:8px;padding-block:32px}.v2-current-hero-copy{position:relative;z-index:10;padding-block:16px}
.v2-current-hero-copy h1{max-width:576px;font-family:"Barlow Condensed","Arial Narrow",sans-serif;font-size:48px;font-weight:700;line-height:1.02;letter-spacing:-.015em;text-transform:none;text-wrap:balance;margin:0}
.v2-current-hero-copy p{margin-top:20px;max-width:448px;font-size:16px;line-height:1.625;color:rgb(255 255 255 / .75);overflow-wrap:break-word}
.v2-current-hero-cta{display:inline-flex;min-height:48px;align-items:center;justify-content:center;border:1px solid transparent;border-radius:8px;background:#f4e500;color:#151515;margin-top:28px;padding:12px 28px;font-size:16px;line-height:24px;font-weight:600;text-decoration:none}.v2-current-hero-cta:hover{background:#fde047}
.v2-current-hero-media{height:224px;min-width:0;display:flex;align-items:center;justify-content:center;background:radial-gradient(ellipse at 60% 49%,rgb(244 229 0 / .53),rgb(244 229 0 / .1) 43%,transparent 72%)}
.v2-current-hero-media img{display:block;width:100%;max-width:none;height:auto;object-fit:contain;transform:scale(1.55);mask-image:none!important;-webkit-mask-image:none!important}
.vehicle-card{min-width:0}.vehicle-card[hidden]{display:none!important}
.vehicle-media-crop{position:relative;aspect-ratio:3/2;overflow:hidden;background:#f3f5f6;isolation:isolate}
.vehicle-media-crop img{position:absolute;width:161.290323%;height:auto;max-width:none;left:-61.290323%;top:-43%;object-fit:initial;transition:transform 260ms ease-out;transform-origin:70% 65%}
.vehicle-media-crop::after{content:"";position:absolute;inset:0;pointer-events:none;box-shadow:inset 0 1px rgb(255 255 255 / .7);background-image:radial-gradient(rgb(21 21 21 / .025) .6px,transparent .6px);background-size:5px 5px;opacity:.5}
.vehicle-card .v2-card-name{font-family:"Public Sans",Barlow,sans-serif;font-size:20px;font-weight:700;letter-spacing:-.025em;line-height:1.25;text-transform:none;margin:0;overflow-wrap:break-word}
.v2-card-category{font-size:11px;letter-spacing:.065em;font-weight:600;text-transform:uppercase;color:#525252}
.v2-card-specs{display:flex;align-items:center;flex-wrap:wrap;gap:10px 16px;margin-block:12px 18px;font-size:13px;color:#525252}.v2-card-specs span{display:inline-flex;align-items:center;gap:6px}.v2-card-specs svg{width:16px;height:16px;flex-shrink:0}
.v2-price-primary{font-size:22px;font-weight:700;line-height:1.3;letter-spacing:-.025em;font-variant-numeric:tabular-nums}.v2-price-secondary{font-size:13px;line-height:1.5;color:#525252;font-variant-numeric:tabular-nums;margin-top:3px}
.v2-card-minimum{font-size:13px;color:#525252;margin-top:14px;line-height:1.5}.v2-card-minimum-totals{font-size:12px;color:#525252;margin-top:3px;line-height:1.5;font-variant-numeric:tabular-nums}
.v2-price-rail-hint{font-size:12px;color:#525252;line-height:1.5;margin-top:14px}
#catalogo input:not([type=range]),#catalogo select,#catalogo button,#catalogo summary{min-height:44px}
#catalogo{background-color:#fff;background-image:radial-gradient(rgb(21 21 21 / .055) .7px,transparent .7px);background-size:20px 20px}
#catalogo input[type=number]{font-size:16px}#catalogo .dual-range-input:focus-visible{outline:2px solid #151515;outline-offset:3px;border-radius:6px}#catalogo .dual-range-input{height:44px}
.dual-range-wrap{position:relative;height:44px;display:flex;align-items:center}.dual-range-track{position:relative;width:calc(100% - 44px);margin-inline:22px;height:4px;border-radius:999px;background:#e5e7eb}.dual-range-fill{position:absolute;top:0;bottom:0;background:#f4e500;border-radius:999px}.dual-range-input{position:absolute;left:0;top:0;width:100%;height:44px;margin:0;background:transparent;pointer-events:none;-webkit-appearance:none;appearance:none;opacity:1;z-index:3}.dual-range-input::-webkit-slider-thumb{-webkit-appearance:none;appearance:none;pointer-events:auto;width:44px;height:44px;border:0;border-radius:50%;background:transparent;cursor:grab}.dual-range-input::-moz-range-thumb{pointer-events:auto;width:44px;height:44px;border:0;border-radius:50%;background:transparent;cursor:grab}.dual-range-thumb-visual{position:absolute;top:50%;width:18px;height:18px;border-radius:50%;background:#151515;border:2.5px solid #f4e500;box-shadow:0 2px 6px rgb(21 21 21 / .2);transform:translate(-50%,-50%);pointer-events:none;z-index:2}.dual-range-input:focus-visible+.dual-range-thumb-visual{box-shadow:0 0 0 4px rgb(244 229 0 / .45)}
@media(min-width:640px){.v2-content-shell{padding-inline:32px}.v2-current-logo{width:176px}.v2-current-hero-grid{padding-block:40px}.v2-current-hero-copy h1{font-size:60px}.v2-current-hero-copy p{font-size:20px}.v2-current-hero-media{height:288px}}
@media(min-width:768px){.v2-desktop-nav{display:flex}.v2-mobile-nav{display:none}}
@media(min-width:1024px){.v2-current-hero-grid{grid-template-columns:.95fr 1.05fr;gap:32px;padding-block:32px}.v2-current-hero-copy{padding-block:32px}.v2-current-hero-copy h1{font-size:76px}.v2-current-hero-media{height:380px}}
@media(hover:hover) and (pointer:fine){.vehicle-card:hover .vehicle-media-crop img{transform:scale(1.025)}}
@media(prefers-reduced-motion:reduce){html{scroll-behavior:auto}*,*::before,*::after{animation:none!important;transition:none!important}.vehicle-card:hover .vehicle-media-crop img{transform:none}}
'''

DUAL_RANGE = '''<div class="dual-range-wrap" id="dual-range-container"><div class="dual-range-track"><div class="dual-range-fill" id="dual-range-fill" style="left:0;right:0"></div></div><input aria-label="Precio mínimo" aria-describedby="price-range-readout" class="dual-range-input" id="range-min" max="75" min="35" step="0.01" type="range" value="35"/><span aria-hidden="true" class="dual-range-thumb-visual" id="thumb-min-visual" style="left:22px"></span><input aria-label="Precio máximo" aria-describedby="price-range-readout" class="dual-range-input" id="range-max" max="75" min="35" step="0.01" type="range" value="75"/><span aria-hidden="true" class="dual-range-thumb-visual" id="thumb-max-visual" style="left:calc(100% - 22px)"></span></div>'''


def replace_element_by_id(markup: str, element_id: str, replacement: str) -> str:
    start = re.search(rf'<([a-z][a-z0-9]*)\b[^>]*\bid="{re.escape(element_id)}"[^>]*>', markup, flags=re.I)
    if not start:
        return markup
    tag = start[1]
    depth = 1
    for token in re.finditer(rf'</?{tag}\b[^>]*>', markup[start.end():], flags=re.I):
        depth += -1 if token[0].startswith('</') else 1
        if depth == 0:
            return markup[:start.start()] + replacement + markup[start.end()+token.end():]
    raise ValueError(f"Unbalanced {tag} element: {element_id}")


def number(value: float) -> str:
    return f"{value:.2f}"


def currency(value: float, code: str) -> str:
    return ("US$" if code == "USD" else "C$") + f"{value:,.2f}"


def card(slug: str) -> str:
    v = VEHICLES[slug]
    attrs = {
        "data-slug": slug, "data-name": v["name"], "data-category": v["categorySlug"],
        "data-category-label": CATEGORIES[v["categorySlug"]],
        "data-usd-day": number(v["dailyUsd"]), "data-nio-day": number(v["dailyNio"]),
        "data-usd-hour": number(v["hourlyUsd"]), "data-nio-hour": number(v["hourlyNio"]),
        "data-min-days": str(v["minimumRentalDays"]),
    }
    attr_text = " ".join(f'{key}="{html.escape(value, quote=True)}"' for key, value in attrs.items())
    minimum = v["minimumRentalDays"]
    totals = f'Total mínimo: {currency(v["dailyUsd"] * minimum, "USD")} / {currency(v["dailyNio"] * minimum, "NIO")}'
    return f'''<article class="vehicle-card flex flex-col bg-white border border-black/10 rounded-2xl overflow-hidden shadow-sm" {attr_text}>
<div class="vehicle-media-crop" data-original-photo="{PHOTO_URLS[slug]}" title="Recorte visual de la fotografía original; afiche completo en la ficha."><img src="{PHOTO_URLS[slug]}" alt="{html.escape(v['photos'][0]['altText'])}" width="1004" height="591" loading="lazy" /></div>
<div class="p-5 flex flex-col flex-1 justify-between gap-5">
<div><p class="v2-card-category mb-2">{CATEGORIES[v['categorySlug']]}</p><h3 class="v2-card-name">{v['name']}</h3>
<p class="v2-card-specs"><span><svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="7" r="3"/><path d="M5 21v-2a7 7 0 0 1 14 0v2"/></svg>{v['seats']} pasajeros</span><span><svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"><path d="M7 4v16m10-16v16M7 8h10M7 16h10"/><circle cx="7" cy="4" r="1.5"/><circle cx="17" cy="4" r="1.5"/><circle cx="7" cy="20" r="1.5"/><circle cx="17" cy="20" r="1.5"/></svg>{v['transmission']}</span></p>
<p class="v2-price-primary" data-role="price-primary">{currency(v['dailyUsd'],'USD')} <span class="text-sm font-normal">por día</span></p><p class="v2-price-secondary" data-role="price-secondary">{currency(v['dailyNio'],'NIO')} por día</p>
<p class="v2-card-minimum" data-role="minimum">Mínimo {minimum} días</p><p class="v2-card-minimum-totals" data-role="minimum-totals">{totals}</p></div>
<a href="#" title="Referencia visual: ficha de {v['name']}" class="w-full min-h-11 rounded-lg bg-primary text-on-primary font-semibold text-sm flex items-center justify-center gap-2 hover:bg-primary/90 focus-visible:outline focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-on-surface transition-colors"><span>Ver vehículo</span><svg aria-hidden="true" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14m-6-6 6 6-6 6"/></svg></a>
</div></article>'''


def build(source: Path, destination: Path) -> None:
    source, destination = source.resolve(), destination.resolve()
    markup = source.read_text(encoding="utf-8-sig")
    for old,new in {
        'search-vehicle':'search-input','filter-currency':'currency-select',
        'filter-modality':'rate-select','filter-sort':'sort-select',
        'price-readout':'price-range-readout','slider-container':'dual-range-container',
        'slider-active-band':'dual-range-fill','thumb-min':'thumb-min-visual',
        'thumb-max':'thumb-max-visual',
    }.items():
        markup = markup.replace(f'id="{old}"',f'id="{new}"').replace(f'for="{old}"',f'for="{new}"')
    markup = re.sub(r'\bcat-tab\b','category-tab',markup)
    markup = re.sub(r'<meta\b[^>]*name="viewport"[^>]*>', '<meta name="viewport" content="width=device-width, initial-scale=1"/>', markup, flags=re.I)
    markup = re.sub(r'<header\b.*?</header>', HEADER, markup, count=1, flags=re.S | re.I)
    main_start = re.search(r'<main\b[^>]*>',markup,re.I)
    if not main_start:
        raise ValueError('No main element found.')
    before, main = markup[:main_start.start()], markup[main_start.start():]
    main = re.sub(r'<section\b.*?</section>',HERO,main,count=1,flags=re.S | re.I)
    main = re.sub(r'<main\b[^>]*>',lambda m:re.sub(r'\bpt-16\b','',m[0]),main,count=1,flags=re.I)
    markup = before + main
    markup = re.sub(r'<main\b([^>]*)>', lambda m: '<main' + (m[1] if re.search(r'\bid=', m[1]) else m[1] + ' id="contenido"') + '>', markup, count=1, flags=re.I)
    markup = re.sub(r'<form\b(?![^>]*\bid=)([^>]*)>',r'<form id="filter-form"\1>',markup,count=1,flags=re.I)
    markup = replace_element_by_id(markup,'dual-range-container',DUAL_RANGE)

    def category_data(match: re.Match[str]) -> str:
        button=match[0]
        if 'data-category=' not in button:
            label=html.unescape(re.sub(r'<[^>]+>','',button)).strip()
            button=button.replace('<button',f'<button data-category="{html.escape(label,quote=True)}"',1)
        return button
    markup=re.sub(r'<button\b[^>]*\bclass="[^"]*\bcategory-tab\b[^\"]*"[^>]*>.*?</button>',category_data,markup,flags=re.S|re.I)

    found_articles = list(re.finditer(r'<article\b.*?</article>', markup, flags=re.S | re.I))
    if not found_articles:
        raise ValueError(f"No vehicle articles found in {source}")
    first_slugs = SLUGS[:len(found_articles)]
    if len(found_articles) > len(SLUGS):
        raise ValueError("The review supports only the three verified example vehicles.")
    index = iter(first_slugs)
    markup = re.sub(r'<article\b.*?</article>', lambda _: card(next(index)), markup, flags=re.S | re.I)
    if 'id="vehicle-grid"' not in markup:
        first_article=markup.index('<article')
        grid_start=markup.rfind('<div',0,first_article)
        grid_end=markup.index('>',grid_start)+1
        markup=markup[:grid_start]+markup[grid_start:grid_end].replace('<div','<div id="vehicle-grid"',1)+markup[grid_end:]
    if 'id="result-count"' not in markup:
        grid=re.search(r'<div\b[^>]*\bid="vehicle-grid"[^>]*>',markup)
        assert grid
        counter=f'<p id="result-count" class="text-sm text-on-surface-variant" aria-live="polite">Mostrando {len(found_articles)} vehículos</p>'
        markup=markup[:grid.start()]+counter+markup[grid.start():]

    # Remove generated simulation scripts; the parent supplies a separate review-only range module.
    markup = re.sub(r'<script\b([^>]*)>(.*?)</script>', lambda m: m[0] if re.search(r'\bsrc=|\bid="tailwind-config"',m[1]) else '', markup, flags=re.S | re.I)
    markup = re.sub(r'<img\b[^>]*>', lambda m: re.sub(r'\bsrc="[^"]*"', 'src="assets/logo.png"', m[0]) if re.search(r'alt="(?:Logo de )?L Rent A Car"',m[0],re.I) else m[0], markup, flags=re.I)
    markup = markup.replace('</head>', '<style id="revision-v2-styles">'+CSS+'</style></head>')
    markup = markup.replace('</body>', '<script src="showroom-range-v2.js" defer></script></body>')
    if 'id="price-range-readout"' in markup:
        markup = markup.replace('id="price-range-readout"', 'id="price-range-readout" aria-live="polite" aria-atomic="true"')
    for control_id, name in (("range-min","Precio mínimo"),("range-max","Precio máximo")):
        pattern = rf'<input\b(?=[^>]*\bid="{control_id}")[^>]*>'
        def label_range(match: re.Match[str], label: str = name) -> str:
            element = match[0]
            if 'aria-label=' not in element:
                element = element.replace('<input', f'<input aria-label="{label}"', 1)
            if 'aria-describedby=' not in element:
                element = element.replace('<input', '<input aria-describedby="price-range-readout"', 1)
            return element
        markup = re.sub(pattern, label_range, markup)
    if 'stitch-placeholder' in markup or re.search(r'<img\b[^>]*\bsrc="[^"]*aida[^\"]*"',markup):
        raise ValueError("An unverified generated image remains in the review.")
    destination.write_text(markup, encoding="utf-8")
    print(f"Prepared {destination.relative_to(ROOT)} ({len(found_articles)} authentic vehicle examples).")


if __name__ == '__main__':
    if len(sys.argv) == 3:
        build(Path(sys.argv[1]),Path(sys.argv[2]))
    elif len(sys.argv) == 1:
        for device in ("desktop","mobile"):
            source = DESIGNS / f"home-v2-{device}.html"
            if source.exists():
                build(source,DESIGNS / f"home-v2-{device}-review.html")
    else:
        raise SystemExit("Usage: Build-Revision2.py [INPUT.html OUTPUT.html]")
