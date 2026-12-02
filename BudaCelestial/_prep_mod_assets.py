"""Prepara os sprites do Buda Celestial para o mod (recortes + icones)."""
from PIL import Image
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "BudaCelestial")
BOSSES = os.path.join(ROOT, "Content", "NPCs", "Bosses")
HOSTILE = os.path.join(ROOT, "Content", "Projectiles", "Hostile")
BOSSITEMS = os.path.join(ROOT, "Content", "Items", "BossItems")
MATERIALS = os.path.join(ROOT, "Content", "Items", "Materials")
ACCESSORIES = os.path.join(ROOT, "Content", "Items", "Accessories")


def load(p):
    return Image.open(os.path.join(SRC, p)).convert("RGBA")


def save(im, folder, name, size=None):
    if size:
        im = im.resize((size, size), Image.NEAREST)
    os.makedirs(folder, exist_ok=True)
    im.save(os.path.join(folder, name))
    print("->", os.path.relpath(os.path.join(folder, name), ROOT), im.size)


# ---- Boss: texturas principais -------------------------------------------
fase1 = load("Boss/BudaCelestial_Fase1_Idle_Base.png")
fase2 = load("Boss/BudaCelestial_Fase2_Desperto.png")
fase3 = load("Boss/BudaCelestial_Fase3_Celestial.png")
copia = load("Boss/BudaCelestial_Fase1_CopiaEspiritual.png")
sheet = load("Animation/BudaCelestial_Idle_Sheet.png")

save(fase1, BOSSES, "BudaCelestial.png")
save(sheet, BOSSES, "BudaCelestial_IdleSheet.png")
save(fase2, BOSSES, "BudaCelestial_Fase2.png")
save(fase3, BOSSES, "BudaCelestial_Fase3.png")
save(copia, BOSSES, "BudaCelestial_Copia.png")

# Head boss icon: cabeca = topo central do sprite (halo + rosto).
head = fase1.crop((118, 10, 278, 170))
save(head, BOSSES, "BudaCelestial_Head_Boss.png", size=64)

# ---- Projeteis ------------------------------------------------------------
save(load("Projectiles/EsferaDaIluminacao.png"), HOSTILE, "EsferaDaIluminacao.png")
save(load("Projectiles/MandalaGiratoria.png"), HOSTILE, "MandalaGiratoria.png")
save(load("Projectiles/FeixeDeLuzVertical.png"), HOSTILE, "FeixeDeLuz.png")
save(load("Projectiles/FeixeDeLuzVertical.png"), HOSTILE, "RaioDaSabedoria.png")
save(load("Effects/ExplosaoDivina.png"), HOSTILE, "ExplosaoDivina.png")
save(copia, HOSTILE, "CopiaEspiritual.png", size=200)
save(copia, HOSTILE, "MaoDaIluminacao.png", size=160)

# ---- Icones de itens (recortes das particulas douradas) -------------------
part = load("Particles/ParticulasDouradas.png")

# Encontra componentes conectados (por alpha) para recortar elementos limpos.
w, h = part.size
seen = [[False] * w for _ in range(h)]
boxes = []
for y in range(h):
    for x in range(w):
        if part.getpixel((x, y))[3] > 20 and not seen[y][x]:
            stack = [(x, y)]
            seen[y][x] = True
            minx = maxx = x
            miny = maxy = y
            while stack:
                cx, cy = stack.pop()
                minx, maxx = min(minx, cx), max(maxx, cx)
                miny, maxy = min(miny, cy), max(maxy, cy)
                for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, -1), (1, -1), (-1, 1)):
                    nx, ny = cx + dx, cy + dy
                    if 0 <= nx < w and 0 <= ny < h and not seen[ny][nx] and part.getpixel((nx, ny))[3] > 20:
                        seen[ny][nx] = True
                        stack.append((nx, ny))
            area = (maxx - minx + 1) * (maxy - miny + 1)
            if area >= 25:
                boxes.append((area, minx, miny, maxx, maxy))
boxes.sort(reverse=True)
print("elementos encontrados:")
for i, b in enumerate(boxes):
    print(i, "area", b[0], "box", b[1:])


def element(idx, pad=2):
    _, x0, y0, x1, y1 = boxes[idx]
    return part.crop((max(0, x0 - pad), max(0, y0 - pad),
                      min(w, x1 + 1 + pad), min(h, y1 + 1 + pad)))


# Escolha visual pelos indices listados acima (maior area = estrela grande,
# chama e losango vem logo depois).
estrela = chama = losango = None
for i, b in enumerate(boxes):
    bw, bh = b[3] - b[1] + 1, b[4] - b[2] + 1
    ratio = bw / max(1, bh)
    if estrela is None and ratio > 0.8 and b[0] > 300:
        estrela = i
for i, b in enumerate(boxes):
    bw, bh = b[3] - b[1] + 1, b[4] - b[2] + 1
    if chama is None and bh > bw * 1.5 and bh >= 16:
        chama = i
for i, b in enumerate(boxes):
    bw, bh = b[3] - b[1] + 1, b[4] - b[2] + 1
    if losango is None and i not in (estrela, chama) and abs(bw - bh) <= 2 and b[0] > 100:
        losango = i
print("estrela", estrela, "chama", chama, "losango", losango)

if losango is not None:
    save(element(losango), MATERIALS, "FragmentoDaIluminacao.png", size=32)
if chama is not None:
    save(element(chama), MATERIALS, "AlmaDoBudaCelestial.png", size=32)

# Amuleto: anel dourado com o losango no centro (composto com a paleta).
GOLD = (250, 187, 57, 255)
GOLD_DARK = (169, 96, 32, 255)
GOLD_LIGHT = (255, 246, 216, 255)
amulet = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
px = amulet.load()
cx = cy = 15.5
for y in range(32):
    for x in range(32):
        d = ((x - cx) ** 2 + (y - cy) ** 2) ** 0.5
        if 11.0 <= d <= 13.5:
            px[x, y] = GOLD if d > 12.0 else GOLD_DARK
if losango is not None:
    gem = element(losango).resize((14, 14), Image.NEAREST)
    amulet.alpha_composite(gem, (9, 9))
save(amulet, ACCESSORIES, "AmuletoDaCompaixao.png")

# Item de invocacao: a mandala reduzida e um talisman perfeito.
save(load("Projectiles/MandalaGiratoria.png"), BOSSITEMS, "OferendaCelestial.png", size=32)

# Saco do Buda: bolsa dourada simples + brilho.
bag = Image.new("RGBA", (32, 32), (0, 0, 0, 0))
px = bag.load()
BROWN = (126, 71, 28, 255)
BROWN_D = (70, 40, 12, 255)
for y in range(10, 31):
    for x in range(4, 28):
        fx = (x - 15.5) / 12.0
        fy = (y - 12.0) / 19.0
        if fx * fx + fy * fy <= 1.0:
            edge = fx * fx + fy * fy > 0.78
            px[x, y] = BROWN_D if edge else (GOLD_DARK if y < 14 else BROWN)
for x in range(10, 22):
    px[x, 9] = GOLD
    px[x, 10] = GOLD_DARK
# no do saco
for y in range(5, 10):
    px[15, y] = GOLD
    px[16, y] = GOLD_DARK
star = element(estrela) if estrela is not None else None
if star:
    s = star.resize((10, 10), Image.NEAREST)
    bag.alpha_composite(s, (8, 16))
save(bag, BOSSITEMS, "SacoDoBuda.png")

print("OK")