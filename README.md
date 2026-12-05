<h1 align="center">Eccos do Abismo</h1>

<p align="center">
  <strong>Um mod de Terraria com biomas abissais, armaduras nórdicas e magia rúnica.</strong>
  <br>
  tModLoader · Em desenvolvimento
</p>

<p align="center">
  <img src="artwork/conceitos/buda-celestial/Bioma%20buda.png" width="720" alt="Arte de conceito do bioma do Buda Celestial">
  <br>
  <em>Arte de conceito do bioma do Buda Celestial</em>
</p>

## O que tem no mod

| Conteúdo | Destaques |
| --- | --- |
| 🌘 **Biomas** | O Abismo, o Jardim, o bioma do Buda e o Interlúnio, uma dimensão suspensa entre as fases da lua. |
| 🛡️ **Armaduras** | Conjuntos como Frostbite, Âmbar Nórdico e Névoa Rubra. |
| 💠 **Acessórios** | Amuleto da Compaixão, Coração do Vazio, Olho Celestial e Semente do Loto. |
| ✨ **Combate** | Dano rúnico e efeitos como Chamas Azuis do Tormento. |

## Como jogar

O mod roda no **tModLoader** e depende da **Subworld Library**. Se você já tiver o arquivo `EcosDoAbismo.tmod`, coloque-o na pasta `Mods` do tModLoader, habilite o mod e a dependência e recarregue os mods.

## Código-fonte

```bash
git clone https://github.com/jaumm0/Eccos-do-Abismo-Mod-terraria-.git EcosDoAbismo
```

Clone o repositório na pasta `ModSources` do tModLoader. Com a Subworld Library instalada, abra **Área de trabalho → Fontes de mods** no tModLoader e compile `EcosDoAbismo`.

## Onde encontrar cada arquivo

| Pasta ou arquivo | Conteúdo |
| --- | --- |
| `Content/` | Conteúdo usado no jogo, com os sprites ao lado das classes correspondentes. |
| `Content/NPCs/` | Eirik, inimigos da invasão e chefes, incluindo Fenrir em `Bosses/`. |
| `Content/Items/`, `Content/Tiles/` | Equipamentos, recompensas, materiais, blocos e móveis. |
| `Content/Projectiles/`, `Content/Particles/` | Projéteis, efeitos e partículas. Os golpes do Fenrir ficam em `Content/Projectiles/FenrirCombat/`. |
| `Common/`, `Content/Systems/` | Lógica compartilhada e sistemas de conteúdo, incluindo a progressão da loja e a Noite do Fimbulwinter. |
| `Localization/` | Textos do mod em português e inglês. |
| `artwork/conceitos/` | Artes originais e referências de armaduras, blocos, chefes e biomas. |
| `artwork/BudaCelestial/` | Sprites de trabalho, fontes de animação e ferramentas de recorte do Buda Celestial. |
| `tools/legacy/` | Scripts históricos de migração de blocos. Eles citam caminhos e materiais da pasta original. |
| `bin/`, `obj/`, `dist/` | Arquivos locais de compilação, pacotes e prévias. |
| `build.txt`, `description.txt` | Configuração de build e descrição exibida no tModLoader. |

Ao mexer nos sprites de jogo, mantenha o caminho esperado pelo tModLoader ou atualize a referência correspondente no código. As artes de trabalho e as ferramentas ficam fora do pacote do mod.
