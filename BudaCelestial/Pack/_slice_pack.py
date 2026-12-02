# -*- coding: utf-8 -*-
"""Fatiador local dos sheets do Pack Buda Celestial.

Lê cada sheet em Sheets/, detecta componentes conexos por alpha, funde
componentes próximos (faíscas/partículas grudam no sprite principal) e
salva cada sprite em Out/<sheet>/NN.png + um manifest.json por sheet.
"""
import json
import os
import sys
from collections import deque

from PIL import Image

ROOT = os.path.dirname(os.path.abspath(__file__))
SHEETS = os.path.join(ROOT, "Sheets")
OUT = os.path.join(ROOT, "Out")

ALPHA_THRESHOLD = 16     # alpha mínimo pra considerar pixel "ligado"
MERGE_DISTANCE = 20      # px: caixas mais próximas que isso viram um sprite
MIN_AREA = 160           # px: componente menor que isso é descartado (ruído)
PADDING = 6              # px transparentes ao redor de cada sprite salvo


def load_mask(im):
    w, h = im.size
    alpha = im.getchannel("A")
    px = alpha.load()
    mask = bytearray(w * h)
    for y in range(h):
        base = y * w
        for x in range(w):
            if px[x, y] > ALPHA_THRESHOLD:
                mask[base + x] = 1
    return mask, w, h


def components(mask, w, h):
    seen = bytearray(w * h)
    comps = []
    for start in range(w * h):
        if not mask[start] or seen[start]:
            continue
        q = deque([start])
        seen[start] = 1
        minx = maxx = start % w
        miny = maxy = start // w
        area = 0
        while q:
            idx = q.popleft()
            area += 1
            x = idx % w
            y = idx // w
            minx = min(minx, x); maxx = max(maxx, x)
            miny = min(miny, y); maxy = max(maxy, y)
            for dy in (-1, 0, 1):
                for dx in (-1, 0, 1):
                    nx, ny = x + dx, y + dy
                    if 0 <= nx < w and 0 <= ny < h:
                        nidx = ny * w + nx
                        if mask[nidx] and not seen[nidx]:
                            seen[nidx] = 1
                            q.append(nidx)
        comps.append([minx, miny, maxx, maxy, area])
    return comps


def merge_boxes(boxes):
    boxes = [list(b) for b in boxes]
    changed = True
    while changed:
        changed = False
        for i in range(len(boxes)):
            for j in range(i + 1, len(boxes)):
                a, b = boxes[i], boxes[j]
                gap_x = max(b[0] - a[2], a[0] - b[2], 0)
                gap_y = max(b[1] - a[3], a[1] - b[3], 0)
                if gap_x <= MERGE_DISTANCE and gap_y <= MERGE_DISTANCE:
                    boxes[i] = [min(a[0], b[0]), min(a[1], b[1]),
                                max(a[2], b[2]), max(a[3], b[3]),
                                a[4] + b[4]]
                    del boxes[j]
                    changed = True
                    break
            if changed:
                break
    return [b for b in boxes if b[4] >= MIN_AREA]


def row_order(boxes, rows_tol):
    boxes = sorted(boxes, key=lambda b: (b[1], b[0]))
    rows = []
    for b in boxes:
        cy = (b[1] + b[3]) / 2
        if rows and abs(cy - rows[-1][0]) <= rows_tol:
            rows[-1][1].append(b)
        else:
            rows.append([cy, [b]])
    ordered = []
    for _, row in rows:
        ordered.extend(sorted(row, key=lambda b: b[0]))
    return ordered


def slice_sheet(path):
    name = os.path.splitext(os.path.basename(path))[0]
    im = Image.open(path).convert("RGBA")
    mask, w, h = load_mask(im)
    comps = components(mask, w, h)
    boxes = merge_boxes(comps)
    boxes = row_order(boxes, rows_tol=max(24, h // 12))

    out_dir = os.path.join(OUT, name)
    os.makedirs(out_dir, exist_ok=True)
    manifest = []
    for i, b in enumerate(boxes):
        x0 = max(0, b[0] - PADDING)
        y0 = max(0, b[1] - PADDING)
        x1 = min(w, b[2] + 1 + PADDING)
        y1 = min(h, b[3] + 1 + PADDING)
        crop = im.crop((x0, y0, x1, y1))
        fname = f"{name}_{i:02d}.png"
        crop.save(os.path.join(out_dir, fname))
        manifest.append({"file": fname, "x": x0, "y": y0,
                         "w": x1 - x0, "h": y1 - y0})
    with open(os.path.join(out_dir, "manifest.json"), "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=1)
    print(f"{name}: {len(manifest)} sprites")


def main():
    if len(sys.argv) > 1:
        targets = [os.path.join(SHEETS, a + ".png") for a in sys.argv[1:]]
    else:
        targets = [os.path.join(SHEETS, f) for f in sorted(os.listdir(SHEETS))
                   if f.lower().endswith(".png")]
    os.makedirs(OUT, exist_ok=True)
    for t in targets:
        slice_sheet(t)


if __name__ == "__main__":
    main()