# -*- coding: utf-8 -*-
"""Aplica a arte "Tabua de madeira nordica.png" (32x25, 3 tabuas empilhadas)
ao bloco TabuaMadeiraNordica ja existente no mod:

  1. Backup da arte antiga 54x54 -> _backup_molduras/antigas/
  2. Gera o icone do item 16x16 (trim + escala NEAREST centralizada)
  3. Gera um original 54x54 uniforme (9 molduras 16x16, pitch 18px) a partir
     da arte, para o make_vanilla_sheets.py montar a sheet vanilla 288x270
"""
from PIL import Image, ImageChops
import os, shutil

ROOT = r"D:\Nova pasta\EcosDoAbismo"
SRC = os.path.join(ROOT, "Tabua de madeira nordica.png")
BACKUP_DIR = os.path.join(ROOT, "_backup_molduras")
OLD_DIR = os.path.join(BACKUP_DIR, "antigas")
ITEM_ICON = os.path.join(ROOT, "Content", "Items", "Placeable", "BiomaNordico", "TabuaMadeiraNordica.png")
TILE_ORIG = os.path.join(BACKUP_DIR, "TabuaMadeiraNordicaTile.png")

src = Image.open(SRC).convert("RGBA")

# ---------- util ----------
def trim(im):
    bbox = im.getbbox()
    return im.crop(bbox) if bbox else im

def make_opaque(img):
    px = img.load()
    for y in range(img.height):
        for x in range(img.width):
            if px[x, y][3] < 250:
                filled = px[x, max(0, y - 1)]
                px[x, y] = filled
    return img

def make_tileable(img, band=3):
    w, h = img.size
    rolled = ImageChops.offset(img, w // 2, h // 2)
    rpx = rolled.load()
    ipx = img.load()
    out = rolled.copy()
    opx = out.load()
    for y in range(h):
        for x in range(w):
            d = min(x, w - 1 - x, y, h - 1 - y)
            if d < band:
                a = (min(x, w - 1 - x, y, h - 1 - y) + 1) / (band + 1.0)
                a = a * a
                r0, g0, b0 = rpx[x, y][:3]
                r1, g1, b1 = ipx[x, y][:3]
                opx[x, y] = (int(r1 * a + r0 * (1 - a)),
                             int(g1 * a + g0 * (1 - a)),
                             int(b1 * a + b0 * (1 - a)), 255)
    return out

# ---------- 1) backup da arte antiga ----------
os.makedirs(OLD_DIR, exist_ok=True)
old_backup = os.path.join(OLD_DIR, "TabuaMadeiraNordicaTile.png")
if not os.path.exists(old_backup):
    shutil.copy2(TILE_ORIG, old_backup)
old_icon_backup = os.path.join(OLD_DIR, "TabuaMadeiraNordica_item.png")
if not os.path.exists(old_icon_backup):
    shutil.copy2(ITEM_ICON, old_icon_backup)
print("backup da arte antiga ok")

# ---------- 2) icone do item 16x16 ----------
body = trim(src)                       # ~32x25
scale = 16 / max(body.size)
w, h = max(1, round(body.width * scale)), max(1, round(body.height * scale))
icon_body = body.resize((w, h), Image.NEAREST)
icon = Image.new("RGBA", (16, 16), (0, 0, 0, 0))
icon.paste(icon_body, ((16 - w) // 2, (16 - h) // 2), icon_body)
icon.save(ITEM_ICON)
print("icone do item:", icon.size)

# ---------- 3) original 54x54 uniforme ----------
interior = trim(src).resize((16, 16), Image.NEAREST)
interior = make_opaque(interior)
interior = make_tileable(interior, band=3)
q = interior.convert("RGB").quantize(colors=6, method=Image.MEDIANCUT).convert("RGBA")

sheet = Image.new("RGBA", (54, 54), (0, 0, 0, 0))
for r in range(3):
    for c in range(3):
        sheet.paste(q, (c * 18 + 1, r * 18 + 1), q)
sheet.save(TILE_ORIG)
print("original 54x54 ok (9 molduras uniformes)")