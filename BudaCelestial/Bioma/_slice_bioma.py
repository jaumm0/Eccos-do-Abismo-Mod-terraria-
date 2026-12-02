# -*- coding: utf-8 -*-
"""Recorta os sprites das sheets do Bioma Buda em PNGs individuais.

Fundo das sheets é quase-preto (#050208-ish), então a detecção é por
luminância. A detecção de componentes roda em meia resolução (rápido) e
a caixa de cada sprite é refinada em resolução cheia.
"""
import os
import sys
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))  # mod/
SRC = os.path.join(os.path.dirname(ROOT), "BudaCelestial", "Bioma")
OUT = os.path.join(SRC, "Sprites")

LUM_THRESHOLD = 30          # luminância mínima pra contar como sprite
HALF_RES_DETECT = True      # detecta em 1920x1080
MERGE_GAP = 10              # px (full-res) para juntar brilhos próximos
PAD = 6                     # padding transparente ao redor de cada recorte
MIN_AREA = 36               # área mínima (full-res) pra manter um componente

# Bandas Y (full-res) por seção, medidas nas previews
SHEETS = {
    "Sheet1_Blocos_Minerais_raw.png": [
        ("bloco",    0,    950),
        ("mineracao", 950,  1390),
        ("minério",  1390, 1730),
        ("item",     1730, 2160),
    ],
    "Sheet2_Bioma_Decor_Portal_Fundo_raw.png": [
        ("bioma",    0,    390),
        ("decoracao", 390,  910),
        ("portal",   910,  1560),
        ("fundo",    1560, 2160),
    ],
}


def binary_mask(img, thresh):
    gray = img.convert("L")
    return gray.point(lambda p: 1 if p >= thresh else 0)


def components_half(mask):
    """Componentes conectados em meia resolução (BFS 4-conexo)."""
    w, h = mask.size
    px = mask.load()
    seen = bytearray(w * h)
    boxes = []
    for start in range(w * h):
        if seen[start] or not px[start % w, start // w]:
            continue
        stack = [start]
        seen[start] = 1
        minx = maxx = start % w
        miny = maxy = start // w
        while stack:
            i = stack.pop()
            x, y = i % w, i // w
            if x < minx: minx = x
            if x > maxx: maxx = x
            if y < miny: miny = y
            if y > maxy: maxy = y
            for n in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                nx, ny = n
                if 0 <= nx < w and 0 <= ny < h:
                    j = ny * w + nx
                    if not seen[j] and px[nx, ny]:
                        seen[j] = 1
                        stack.append(j)
        boxes.append((minx, miny, maxx, maxy))
    return boxes


def merge_boxes(boxes, gap):
    """Junta caixas cuja distância (chebyshev) <= gap, até estabilizar."""
    boxes = list(boxes)
    changed = True
    while changed:
        changed = False
        out = []
        while boxes:
            b = boxes.pop()
            grown = (b[0] - gap, b[1] - gap, b[2] + gap, b[3] + gap)
            hit = None
            for i, o in enumerate(out):
                if not (grown[2] < o[0] or o[2] < grown[0] or
                        grown[3] < o[1] or o[3] < grown[1]):
                    hit = i
                    break
            if hit is None:
                out.append(b)
            else:
                o = out.pop(hit)
                merged = (min(b[0], o[0]), min(b[1], o[1]),
                          max(b[2], o[2]), max(b[3], o[3]))
                boxes.append(merged)  # pode atingir outras
                changed = True
        boxes = out
    return boxes


def refine_full(full, box, band, thresh):
    """Refina a caixa em resolução cheia dentro da janela, limitada à banda."""
    scale = 2 if HALF_RES_DETECT else 1
    x0, y0, x1, y1 = box
    # box é relativo à banda (meia-res); band[0] é o topo absoluto da banda
    win = (max(0, x0 * scale - MERGE_GAP),
           max(band[0], band[0] + y0 * scale - MERGE_GAP),
           min(full.width, (x1 + 1) * scale + MERGE_GAP),
           min(band[1], band[0] + (y1 + 1) * scale + MERGE_GAP))
    region = full.crop(win).convert("L")
    m = region.point(lambda p: 1 if p >= thresh else 0)
    bbox = m.getbbox()
    if not bbox:
        return None
    return (win[0] + bbox[0], win[1] + bbox[1],
            win[0] + bbox[2], win[1] + bbox[3])


def slice_sheet(path, sections):
    name = os.path.splitext(os.path.basename(path))[0].replace("_raw", "")
    full = Image.open(path).convert("RGBA")
    count = 0
    for sec, ytop, ybot in sections:
        band = full.crop((0, ytop, full.width, ybot))
        detect = band
        if HALF_RES_DETECT:
            detect = band.resize((band.width // 2, band.height // 2), Image.BILINEAR)
        mask = binary_mask(detect, LUM_THRESHOLD)
        boxes = components_half(mask)
        boxes = merge_boxes(boxes, MERGE_GAP // 2)
        sec_dir = os.path.join(OUT, name, sec)
        os.makedirs(sec_dir, exist_ok=True)
        idx = 0
        for b in boxes:
            area = (b[2] - b[0]) * (b[3] - b[1])
            if area * (4 if HALF_RES_DETECT else 1) < MIN_AREA:
                continue
            fbox = refine_full(full, b, (ytop, ybot), LUM_THRESHOLD)
            if not fbox:
                continue
            fw, fh = fbox[2] - fbox[0], fbox[3] - fbox[1]
            if fw < 6 or fh < 6:
                continue  # poeira / letras de label
            sprite = full.crop(fbox)
            canvas = Image.new("RGBA", (fw + PAD * 2, fh + PAD * 2), (0, 0, 0, 0))
            canvas.paste(sprite, (PAD, PAD))
            canvas.save(os.path.join(sec_dir, "%s_%02d.png" % (sec, idx)))
            idx += 1
            count += 1
    print("%s: %d sprites" % (name, count))
    return count


def main():
    os.makedirs(OUT, exist_ok=True)
    total = 0
    for fname, sections in SHEETS.items():
        path = os.path.join(SRC, fname)
        if not os.path.isfile(path):
            print("FALTA:", path)
            sys.exit(1)
        total += slice_sheet(path, sections)
    print("TOTAL:", total, "sprites em", OUT)


if __name__ == "__main__":
    main()