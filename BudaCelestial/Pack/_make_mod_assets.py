# -*- coding: utf-8 -*-
"""Converte os sprites fatiados do Pack (Out/) em texturas do mod.

Lê BudaCelestial/Pack/Out/<sheet>/<sprite>.png e escreve os PNGs direto em
Content/... (ícones de itens, projéteis, armadura equipada, sheets animados).
Mesmo estilo do _prep_mod_assets.py: PIL, fit com BOX ao reduzir e
NEAREST ao ampliar, canvas transparente.
"""
import os
import shutil

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "BudaCelestial", "Pack", "Out")
CONTENT = os.path.join(ROOT, "Content")

OUT_NAME = {
    "Sheet1": ("Sheet1_Armas", "Sheet1_Armas"),
    "Sheet2": ("Sheet2_Armaduras", "Sheet2_Armaduras"),
    "Sheet3": ("Sheet3_Acessorios", "Sheet3_Acessorios"),
    "Sheet4r": ("Sheet4r_Materiais", "Sheet4r_Materiais"),
    "Sheet5": ("Sheet5_VFX", "Sheet5_VFX"),
    "Sheet6": ("Sheet6_BossVFX", "Sheet6_BossVFX"),
    "Sheet8": ("Sheet8_ArmasEfeitos", "Sheet8_Efeito"),
    "Portal": ("Sheet7_PortalFrames", "PortalFrame"),
}


def load(sheet, idx, name=None):
    """Abre Out/<sheet>/<sprite>. — idx numérico ou nome completo."""
    if name is None:
        folder, prefix = OUT_NAME[sheet]
        name = f"{prefix}_{idx:02d}.png"
    else:
        folder = OUT_NAME.get(sheet, (sheet,))[0]
    path = os.path.join(OUT, folder, name)
    return Image.open(path).convert("RGBA")


def tight(im):
    """Recorta o bbox do alpha."""
    bbox = im.getbbox()
    return im.crop(bbox) if bbox else im


def fit(im, box):
    """Escala preservando aspecto para CABER em box (BOX p/ baixo, NEAREST p/ cima)."""
    w, h = im.size
    scale = min(box[0] / w, box[1] / h)
    if scale < 1.0:
        size = (max(1, round(w * scale)), max(1, round(h * scale)))
        return im.resize(size, Image.BOX)
    if scale > 1.0:
        size = (max(1, round(w * scale)), max(1, round(h * scale)))
        return im.resize(size, Image.NEAREST)
    return im


def save_mod(im, rel):
    path = os.path.join(CONTENT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)
    print("->", os.path.relpath(path, ROOT), im.size)


def icon(im, rel, box=(32, 32)):
    save_mod(fit(tight(im), box), rel)


def centered(im, box, rel):
    """fit dentro de box, centrado em canvas transparente."""
    cell = fit(tight(im), box)
    out = Image.new("RGBA", box, (0, 0, 0, 0))
    out.alpha_composite(cell, ((box[0] - cell.width) // 2, (box[1] - cell.height) // 2))
    save_mod(out, rel)


def sheet_horizontal(paths, cw, ch, rel):
    """Empacota frames em células uniformes cw×ch, fit-centered."""
    out = Image.new("RGBA", (cw * len(paths), ch), (0, 0, 0, 0))
    for i, im in enumerate(paths):
        cell = fit(tight(im), (cw, ch))
        out.alpha_composite(cell, (i * cw + (cw - cell.width) // 2, (ch - cell.height) // 2))
    save_mod(out, rel)


# ---------------------------------------------------------------- ícones
def build_icons():
    icon(load("Sheet1", 0), "Items/Weapons/Melee/LaminaDaIluminacao.png", (32, 46))
    icon(load("Sheet1", 1), "Items/Weapons/Ranged/ArcoDosMilSois.png", (36, 44))
    icon(load("Sheet1", 2), "Items/Weapons/Melee/TridenteDoEquilibrio.png", (26, 44))
    icon(load("Sheet1", 3), "Items/Weapons/Magic/CajadoDoLotoCelestial.png", (28, 44))
    icon(load("Sheet1", 7), "Items/Weapons/Summon/OrbeDaCompaxao.png", (32, 32))

    icon(load("Sheet2", 0), "Items/Armor/CoroaCelestial.png")
    icon(load("Sheet2", 5), "Items/Armor/MantoDaCompaxao.png")
    icon(load("Sheet2", 2), "Items/Armor/GrevasCelestiais.png")

    icon(load("Sheet3", 1), "Items/Accessories/NucleoDaIluminacao.png")
    icon(load("Sheet3", 4), "Items/Accessories/SementeDoLoto.png")
    icon(load("Sheet3", 7), "Items/Accessories/OlhoCelestial.png")
    icon(load("Sheet3", 2), "Items/Accessories/CoracaoDoBuda.png")
    icon(load("Sheet3", 0), "Items/Accessories/AmuletoDaCompaixao.png")

    icon(load("Sheet4r", 0), "Items/Materials/EssenciaDeLuz.png")
    icon(load("Sheet4r", 5), "Items/Materials/LotoEterno.png")
    icon(load("Sheet4r", 2), "Items/Materials/CristalCelestial.png")
    icon(load("Sheet4r", 9), "Items/Materials/EstilhacoSolar.png")
    icon(load("Sheet4r", 11), "Items/Materials/ChamaDaIluminacao.png")
    icon(load("Sheet4r", 10), "Items/Materials/SeloDoLoto.png")


# ------------------------------------------------------------- projéteis
def build_projectiles():
    centered(load("Sheet8", 0), (48, 48), "Projectiles/LaminaSolar.png")
    centered(load("Sheet1", 5), (56, 32), "Projectiles/FlechaSolar.png")
    centered(load("Sheet1", 2), (24, 44), "Projectiles/TridenteCelestial.png")
    centered(load("Sheet1", 7), (48, 40), "Projectiles/OrbeLoto.png")
    centered(load("Sheet1", 11), (40, 40), "Projectiles/GuardiaoDaCompaxao.png")

    # retexturas dos projéteis hostis do boss (sobrescrevem os antigos)
    icon(load("Sheet5", 1), "Projectiles/Hostile/EsferaDaIluminacao.png", (64, 64))
    icon(load("Sheet5", 4), "Projectiles/Hostile/ExplosaoDivina.png", (128, 128))
    beam = fit(tight(load("Sheet5", 3)), (64, 256))  # coluna vertical obrigatória
    save_mod(beam, "Projectiles/Hostile/FeixeDeLuz.png")
    beam2 = fit(tight(load("Sheet5", 3)), (96, 256))
    save_mod(beam2, "Projectiles/Hostile/RaioDaSabedoria.png")
    # quadrada e centrada: o projétil gira, então precisa ser simétrico no canvas
    centered(load("Sheet5", 13), (160, 160), "Projectiles/Hostile/MandalaGiratoria.png")


# --------------------------------------------------------------- armadura
def build_armor_equips():
    # _Head: topo do frame 06 (coroa na cabeça, antes do corpo dourado)
    f06 = load("Sheet2", 6)
    head = f06.crop((0, 0, f06.width, f06.height // 2))
    save_mod(fit(tight(head), (36, 36)), "Items/Armor/CoroaCelestial_Head.png")
    # _Body: frame 12 (corpo completo equipado, manto dourado)
    save_mod(fit(tight(load("Sheet2", 12)), (40, 40)), "Items/Armor/MantoDaCompaxao_Body.png")
    # _Legs: frame 08 (pernas com grevas douradas)
    save_mod(fit(tight(load("Sheet2", 8)), (40, 40)), "Items/Armor/GrevasCelestiais_Legs.png")


# ---------------------------------------------------------------- sheets
def build_sheets():
    frames = [load("Portal", i) for i in range(8)]
    sheet_horizontal(frames, 96, 144, "Tiles/PortalCelestialTile_Sheet.png")

    src = os.path.join(ROOT, "BudaCelestial", "Pack", "BudaFase2_Anim",
                       "BudaCelestial_Fase2_Sheet.png")
    dst = os.path.join(CONTENT, "NPCs", "Bosses", "BudaCelestial_Fase2Sheet.png")
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copyfile(src, dst)
    print("->", os.path.relpath(dst, ROOT))


if __name__ == "__main__":
    build_icons()
    build_projectiles()
    build_armor_equips()
    build_sheets()
    print("Texturas do Pack geradas.")