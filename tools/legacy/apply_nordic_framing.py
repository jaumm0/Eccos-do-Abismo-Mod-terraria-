# -*- coding: utf-8 -*-
"""Substitui o corpo do TileFrame das classes de bloco nordico 1x1 pela
chamada ao helper NordicFraming.Frame (moldura por exposicao aos vizinhos)."""
import re
import os

TILE_DIR = r"D:\Nova pasta\EcosDoAbismo\Content\Tiles\BiomaNordico"

TILES = [
    "NeveNordicaTile",
    "PedraNordicaTile",
    "PedraNordicaComNeveTile",
    "PedraNordicaEscuraTile",
    "GeloNordicoTile",
    "PedraRunicaGeloLuminescenteTile",
    "RunaPedraAzulLuminosaTile",
    "MadeiraNordicaTile",
    "MadeiraVikingTile",
    "MadeiraYggdrasilTile",
    "TroncoYggdrasilTile",
    "BlocoMadeiraNordicaTile",
    "TabuaMadeiraNordicaTile",
    "PlacaMadeiraNordicaTile",
    "TabuasMadeiraTile",
    "TijolosNordicosTile",
    "ParedePedraGelidaTile",
]

NEW_BODY = (
    "public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) {\n"
    "\t\t\tNordicFraming.Frame(i, j);\n"
    "\t\t\treturn false; // sem o framing padrao do jogo\n"
    "\t\t}"
)

pattern = re.compile(
    r"public override bool TileFrame\(int i, int j, ref bool resetFrame, ref bool noBreak\) \{.*?return false;",
    re.DOTALL,
)

using_re = re.compile(r"^using EcosDoAbismo\.Common\.Utilities;", re.MULTILINE)

for name in TILES:
    path = os.path.join(TILE_DIR, name + ".cs")
    with open(path, "r", encoding="utf-8") as fh:
        text = fh.read()

    text, n = pattern.subn(NEW_BODY, text)
    if n != 1:
        print("ERRO (%d matches):" % n, name)
        continue

    if not using_re.search(text):
        # insere o using depois do primeiro using existente
        text = re.sub(r"^(using [^;]+;)", r"\1\nusing EcosDoAbismo.Common.Utilities;",
                      text, count=1, flags=re.MULTILINE)

    with open(path, "w", encoding="utf-8") as fh:
        fh.write(text)

    print("ok:", name)