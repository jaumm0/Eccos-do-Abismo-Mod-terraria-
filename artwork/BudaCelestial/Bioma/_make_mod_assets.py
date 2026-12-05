# -*- coding: utf-8 -*-
"""Gera as texturas do mod (tiles 16x16, ícones 32x32) a partir dos sprites
recortados da sheet do Bioma Buda (Sprites/). Redução com filtro BOX
(média) — NEAREST em quedas grandes amostra 1 pixel de cada ~20 e fica
suja; BOX mantém o padrão legível em 16x16.

Fonte da verdade dos recortes: manifest.json / _slice_bioma.py
Uso:  python _make_mod_assets.py
"""
import os
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SPR = os.path.join(HERE, "Sprites")
MOD = os.path.dirname(os.path.dirname(os.path.dirname(HERE)))

TILES = os.path.join(MOD, "Content", "Tiles")
PLACE = os.path.join(MOD, "Content", "Items", "Placeable")
MATER = os.path.join(MOD, "Content", "Items", "Materials")

S1 = "Sheet1_Blocos_Minerais"
S2 = "Sheet2_Bioma_Decor_Portal_Fundo"


def trim(img):
    bbox = img.getbbox()
    return img.crop(bbox) if bbox else img


def smart_resize(img, w, h):
    """Reduz com BOX (média — legível em quedas grandes); amplia com NEAREST."""
    f = Image.BOX if (img.width >= w and img.height >= h) else Image.NEAREST
    return img.resize((w, h), f)


def fit(img, w, h):
    """Encaixa mantendo proporção, centralizado em canvas transparente."""
    img = trim(img)
    scale = min(w / img.width, h / img.height)
    nw, nh = max(1, round(img.width * scale)), max(1, round(img.height * scale))
    out = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    out.paste(smart_resize(img, nw, nh), ((w - nw) // 2, (h - nh) // 2))
    return out


def stretch(img, w, h):
    """Preenche o canvas inteiro (blocos sólidos não podem ter borda nula)."""
    return smart_resize(trim(img), w, h)


# (sheet, sprite, pasta de destino, arquivo final, modo, w, h)
JOBS = [
    # Tiles
    (S1, "bloco/bloco_02.png",     TILES, "PedraCelestialTile.png",    stretch, 16, 16),
    (S1, "minério/minério_02.png", TILES, "MinerioCelestialTile.png",  stretch, 16, 16),
    (S1, "bloco/bloco_01.png",     TILES, "BlocoDaIluminacaoTile.png", stretch, 16, 16),
    (S1, "minério/minério_01.png", TILES, "CristalCelestialTile.png",  fit,     16, 16),
    (S2, "bioma/bioma_07.png",     TILES, "FlorDeLotosTile.png",       fit,     16, 16),
    (S2, "portal/portal_05.png",   TILES, "PortalCelestialTile.png",   fit,     32, 34),
    # Ícones de itens
    (S1, "bloco/bloco_02.png",     PLACE, "PedraCelestial.png",        fit,     32, 32),
    (S1, "minério/minério_03.png", MATER, "MinerioCelestial.png",      fit,     32, 32),
    (S1, "bloco/bloco_01.png",     PLACE, "BlocoDaIluminacao.png",     fit,     32, 32),
    (S2, "portal/portal_04.png",   PLACE, "PortalCelestial.png",       fit,     32, 36),
]


def main():
    total = 0
    for sheet, sprite, dest, name, mode, w, h in JOBS:
        src = os.path.join(SPR, sheet, sprite)
        if not os.path.isfile(src):
            print("FALTA:", src)
            continue
        img = Image.open(src).convert("RGBA")
        out = mode(img, w, h)
        os.makedirs(dest, exist_ok=True)
        out.save(os.path.join(dest, name))
        print("OK:", name)
        total += 1
    print("TOTAL:", total, "texturas")


if __name__ == "__main__":
    main()
