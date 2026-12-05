using System;
using System.Collections.Generic;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace EcosDoAbismo.Content.UI
{
    /// <summary>
    /// Módulo de experiência no centro inferior da tela, discreto, com cantos
    /// arredondados: estrela em encaixe escuro, preenchimento dourado com
    /// marcos e contagem centrada. Quando há ponto de evolução, um botão
    /// "Evoluir xN" aparece à direita e abre a mini tela de evolução.
    /// </summary>
    public class BarraDeEvolucao : ModSystem
    {
        private const int LarguraModulo = 236;
        private const int AlturaModulo = 20;
        private const int LarguraPreenchimento = 120;
        private const int LarguraBotao = 84;

        // ---------- Mini tela de evolução ----------
        private static EvolucaoUIState _estado;
        private static UserInterface _interface;
        private static bool _telaVisivel;
        private static GameTime _ultimoGameTime;

        /// <summary>Abre/fecha a mini tela de evolução (botão da barra e "Fechar").</summary>
        public static void AlternarTela() {
            if (Main.dedServ)
                return;

            // A UI nasce na primeira abertura: durante o Load() do mod a
            // localização ainda não está carregada e os textos fixos guardariam
            // as chaves cruas (bug visto no título e nos botões).
            if (_interface == null) {
                _estado = new EvolucaoUIState();
                _estado.Activate();
                _interface = new UserInterface();
            }

            if (_telaVisivel) {
                _telaVisivel = false;
                _interface.SetState(null);
                return;
            }

            _estado.Refresh();
            _interface.SetState(_estado);
            _telaVisivel = true;
        }

        public override void UpdateUI(GameTime gameTime) {
            if (!_telaVisivel || Main.dedServ)
                return;

            if (Main.playerInventory || Main.editChest) {
                _telaVisivel = false;
                _interface.SetState(null);
                return;
            }

            _ultimoGameTime = gameTime;
            _estado.Refresh(); // números vivos: XP e comparativos mudam em tempo real
            _interface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers) {
            int indice = layers.FindIndex(camada => camada.Name == "Vanilla: Resource Bars");
            if (indice >= 0)
                layers.Insert(indice + 1, new LegacyGameInterfaceLayer("EcosDoAbismo: Barra de Evolução",
                    Desenhar, InterfaceScaleType.UI));

            if (!_telaVisivel || Main.dedServ)
                return;
            indice = layers.FindIndex(camada => camada.Name.Equals("Vanilla: Inventory"));
            if (indice == -1)
                return;
            layers.Insert(indice + 1, new LegacyGameInterfaceLayer("EcosDoAbismo: Tela de Evolução",
                () => {
                    _interface.Draw(Main.spriteBatch, _ultimoGameTime);
                    return true;
                },
                InterfaceScaleType.UI));
        }

        private bool Desenhar() {
            Player jogador = Main.LocalPlayer;
            if (Main.gameMenu || !jogador.active)
                return true;
            EvolucaoPlayer evo = jogador.GetModPlayer<EvolucaoPlayer>();
            int necessario = evo.ExperienciaNecessaria();
            float progresso = Utils.Clamp(evo.Experiencia / (float)necessario, 0f, 1f);
            bool comPonto = evo.PontosPendentes > 0;
            float pulso = comPonto ? 0.65f + 0.35f * (float)Math.Sin(Main.GameUpdateCount * 0.17f) : 1f;

            var pixel = TextureAssets.MagicPixel.Value;
            int x = (Main.screenWidth - LarguraModulo) / 2;
            int y = Main.screenHeight - AlturaModulo - 8;

            Rectangle retBotao = new Rectangle(x + LarguraModulo - LarguraBotao - 6, y + 3, LarguraBotao, 14);
            bool hoverBotao = comPonto && retBotao.Contains(Main.mouseX, Main.mouseY);
            Rectangle retModulo = new Rectangle(x, y, LarguraModulo, AlturaModulo);
            bool hover = retModulo.Contains(Main.mouseX, Main.mouseY);
            if (hover)
                Main.LocalPlayer.mouseInterface = true;

            // Moldura arredondada de 2 px (anel externo + contorno) e fundo.
            var moldura = comPonto ? Color.Gold * pulso : new Color(94, 82, 60);
            if (hover)
                moldura = Color.Lerp(moldura, Color.White, 0.35f);
            DesenharArredondado(pixel, new Rectangle(x - 2, y - 2, LarguraModulo + 4, AlturaModulo + 4), moldura);
            DesenharArredondado(pixel, new Rectangle(x - 1, y - 1, LarguraModulo + 2, AlturaModulo + 2), Color.Black * 0.5f);
            DesenharArredondado(pixel, retModulo, new Color(22, 18, 32, 225));
            // Brilho de vidro sutil no topo do módulo.
            Main.spriteBatch.Draw(pixel, new Rectangle(x + 6, y + 1, LarguraModulo - 12, 1), Color.White * 0.08f);

            // Estrela de experiência num encaixe escuro à esquerda.
            Main.spriteBatch.Draw(pixel, new Rectangle(x + 3, y + 3, 14, 14), new Color(12, 10, 20, 220));
            Texture2D estrela = TextureAssets.Item[ItemID.FallenStar].Value;
            Main.spriteBatch.Draw(estrela, new Rectangle(x + 2, y + 2, 16, 16), Color.White);

            // Trilho com preenchimento em três tons (corpo, brilho e sombra).
            int trilhoX = x + 22, trilhoY = y + 4;
            Main.spriteBatch.Draw(pixel, new Rectangle(trilhoX, trilhoY, LarguraPreenchimento, 12),
                new Color(12, 10, 20, 220));
            int larguraPreenchida = (int)((LarguraPreenchimento - 2) * progresso);
            if (larguraPreenchida > 0) {
                Main.spriteBatch.Draw(pixel, new Rectangle(trilhoX + 1, trilhoY + 1, larguraPreenchida, 10),
                    new Color(255, 205, 66));
                Main.spriteBatch.Draw(pixel, new Rectangle(trilhoX + 1, trilhoY + 1, larguraPreenchida, 2),
                    new Color(255, 236, 150, 170));
                Main.spriteBatch.Draw(pixel, new Rectangle(trilhoX + 1, trilhoY + 9, larguraPreenchida, 2),
                    new Color(170, 118, 30, 170));
            }
            // Marcos de 25% para leitura rápida do progresso.
            for (int i = 1; i <= 3; i++)
                Main.spriteBatch.Draw(pixel, new Rectangle(trilhoX + LarguraPreenchimento * i / 4, trilhoY, 1, 12),
                    Color.Black * 0.25f);

            Utils.DrawBorderString(Main.spriteBatch, $"{evo.Experiencia}/{necessario}",
                new Vector2(trilhoX + LarguraPreenchimento / 2f, trilhoY + 6f),
                comPonto ? Color.White : new Color(228, 220, 200), 0.8f, 0.5f, 0.5f);

            // Botão "Evoluir xN": abre a mini tela. Sem ponto, o espaço fica vazio.
            if (comPonto) {
                var fundoBotao = hoverBotao ? new Color(96, 74, 22) : new Color(58, 45, 16);
                var bordaBotao = hoverBotao ? Color.White : Color.Gold * pulso;
                DesenharArredondado(pixel, new Rectangle(retBotao.X - 1, retBotao.Y - 1,
                    retBotao.Width + 2, retBotao.Height + 2), bordaBotao);
                DesenharArredondado(pixel, retBotao, fundoBotao);
                Utils.DrawBorderString(Main.spriteBatch,
                    Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.BotaoAbrir", evo.PontosPendentes),
                    new Vector2(retBotao.X + retBotao.Width / 2f, retBotao.Y + 7f),
                    hoverBotao ? Color.White : Color.Gold, 0.72f, 0.5f, 0.5f);

                if (hoverBotao && Main.mouseLeft && Main.mouseLeftRelease) {
                    AlternarTela();
                    SoundEngine.PlaySound(SoundID.MenuOpen);
                    Main.mouseLeftRelease = false;
                }
            }

            if (hover && !hoverBotao)
                Utils.DrawBorderString(Main.spriteBatch,
                    Language.GetTextValue("Mods.EcosDoAbismo.EvolucaoUI.ExperienciaTooltip",
                        evo.Experiencia, necessario),
                    new Vector2(Main.mouseX + 14, Main.mouseY + 22), Color.White, 0.8f);
            return true;
        }

        /// <summary>
        /// Retângulo com cantos arredondados em pixel art: cinco faixas horizontais
        /// com recuo 3-1-0-1-3 px nas pontas (o MagicPixel não tem cantos próprios).
        /// </summary>
        private static void DesenharArredondado(Texture2D pixel, Rectangle r, Color cor) {
            var sb = Main.spriteBatch;
            sb.Draw(pixel, new Rectangle(r.X + 3, r.Y, r.Width - 6, 1), cor);
            sb.Draw(pixel, new Rectangle(r.X + 1, r.Y + 1, r.Width - 2, 1), cor);
            sb.Draw(pixel, new Rectangle(r.X, r.Y + 2, r.Width, r.Height - 4), cor);
            sb.Draw(pixel, new Rectangle(r.X + 1, r.Y + r.Height - 2, r.Width - 2, 1), cor);
            sb.Draw(pixel, new Rectangle(r.X + 3, r.Y + r.Height - 1, r.Width - 6, 1), cor);
        }
    }
}