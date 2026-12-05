# Buda Celestial — Assets do Boss (SpriteCook)

> **STATUS: JÁ ESTÁ NO JOGO.** Implementado em `Content/NPCs/Bosses/BudaCelestial.cs`
> (3 fases: Despertar aos 60% de vida, Despertar Celestial aos 25%), 7 projéteis
> hostis em `Content/Projectiles/Hostile/`, item de invocação `OferendaCelestial`
> (precisa de Zhyros derrotado), saco de tesouro `SacoDoBuda`, materiais
> `FragmentoDaIluminacao` / `AlmaDoBudaCelestial`, acessório `AmuletoDaCompaixao`
> e flag `downedBudaCelestial` em `DownedBossSystem`. Compila limpo.
> Ícones de itens recortados de `Particles/ParticulasDouradas.png` (script
> `_prep_mod_assets.py`); texturas do jogo copiadas para `Content/` por ele.

Boss gerado no MCP do SpriteCook a partir da [referência original](../conceitos/buda-celestial/BUDA%20CELESTIAL.png)
(recorte do boss salvo em `_ref/buda_ref_boss.png`, asset `9ec967c2-…`).
Todos os sprites foram derivados do sprite canônico da Fase 1 (via
`reference_asset_id`/`edit_asset_id`) para manter rosto, coroa, halo, lótus,
braços e paleta consistentes entre formas.

Projeto SpriteCook: `1bda8a57-9a2c-42ca-9341-28e6e5b77409`
Manifesto completo com asset IDs: `spritecook-assets.json`

## Paleta forçada (10 cores, passada em toda geração)

```
#FFF6D8 #FCF1A9 #F8DD90 #FABB39 #E8942E #C87A28 #A96020 #7E471C #46280C #1A0E04
```

## Estrutura

| Pasta | Conteúdo |
|---|---|
| `Boss/` | Fase 1 (idle base 396×396, pose de ataque, cópia espiritual), Fase 2 (256×256), Fase 3 (396×396) |
| `Projectiles/` | Esfera da Iluminação (74×74), Mandala giratória (256×256), Feixe de luz vertical (274×274) |
| `Effects/` | Explosão divina (154×154) |
| `Particles/` | Partículas douradas — elementos isolados para recorte (88×88) |
| `Animation/` | Spritesheets animadas (baixadas dos jobs) |
| `_ref/` | Recortes da referência + folha de contato de revisão |

## Uso no mod (t Terraria / tModLoader)

- **Pivot**: todo boss/efeito está centrado no canvas — use o centro do frame
  como origem. Nenhum frame desloca o personagem (mesma base canônica).
- **Fases**: troque `Main.npcTexture` por fase (Fase 1 → Fase 2 aos ~60% de
  vida → Fase 3 no despertar final). As três formas compartilham silhueta;
  a Fase 2 é 256×256 — escale 1.55× in-game (ou gere upscaled depois) para
  casar com as fases 1/3.
- **Mandala** (`Projectiles/MandalaGiratoria.png`): use com rotação contínua
  (`projectile.rotation += …`); é simétrica, o giro não "salta".
- **Feixe vertical**: desenhe tile vertical ou escale em Y para o aviso/raio
  da Chuva de Luz e do Círculo da Purificação.
- **Partículas**: `Particles/ParticulasDouradas.png` tem elementos separados —
  recorte por bounding box para criar cada tipo de partícula.
- **Explosão**: use com escala crescente + fade para impacto/onda.

## Animações

- **Idle/Floating (8 frames)** — em processamento; spritesheet vai para `Animation/`.
- Custos medidos: sprite still = **2 créditos** (gpt-image-2, quality low, 1K);
  animação de 8 frames = **20 créditos**. Com o saldo de 40 créditos do plano
  free, coube 1 animação. Próximas sugeridas (na ordem de impacto):
  1. Transformação Fase 2 (fonte: `Boss/BudaCelestial_Fase2_Desperto.png` ≤256)
  2. Morte (fonte: base 256)
  3. Floating/movimento
  4. Ataque Raio da Sabedoria (fonte: pose de ataque, redimensionada a 256)
- Fontes de animação precisam ter ≤256×256 (limitação do modo pixel);
  a versão 256 da base já está em `Boss/BudaCelestial_Fase1_Idle_Base_256.png`.
