using EcosDoAbismo.Common.Effects;
using EcosDoAbismo.Common.Utilities;
using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable;
using EcosDoAbismo.Content.Projectiles;
using EcosDoAbismo.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Magic
{
	/// <summary>
	/// Cajado dos Esquecidos — a arma mágica que ergue os mortos.
	///
	/// O que ela tem de novo é o PREÇO. Existe um cajado de invocação no mod
	/// (<see cref="Summon.CajadoDoGuardiao"/>) e ele paga em mana e em slot de
	/// minion. Este aqui não paga nem um nem outro: paga em vida, e não cobra
	/// slot nenhum. Por isso ele é <see cref="DamageClass.Magic"/> — escala com
	/// equipamento de mago — e por isso o teto de bichos de pé não pode ser o
	/// <c>player.maxMinions</c> (que o mago não tem): o freio é uma contagem
	/// própria, <see cref="MaxVivos"/>.
	///
	/// Botão esquerdo ergue o escolhido, botão direito alterna qual é. O fluxo
	/// de uso alternativo é o mesmo do Cajado do Guardião, que já resolvia
	/// exatamente este problema (o botão direito não pode invocar junto).
	/// </summary>
	public class CajadoDosEsquecidos : ModItem
	{
		/// <summary>Vida paga por invocação — vida ATUAL, não vida máxima.</summary>
		public const int CustoDeVida = 10;

		/// <summary>Quantos Esquecidos podem estar de pé ao mesmo tempo.</summary>
		public const int MaxVivos = 2;

		/// <summary>
		/// A ordem do ciclo e o nome de cada Esquecido. O nome é o da CLASSE
		/// porque é ele que a localização usa no bloco de projéteis
		/// (<c>Mods.EcosDoAbismo.Projectiles.MortoEsquecido.DisplayName</c>) — o
		/// texto do ciclo sai do mesmo lugar que o nome do bicho no jogo, então
		/// não há nome cravado em código nem duas traduções para manter.
		/// </summary>
		private static readonly string[] Chaves = { "MortoEsquecido", "EspectroEsquecido", "CampeaoEsquecido" };

		public override void SetStaticDefaults() {
			// Mesmo tratamento do Cajado do Guardião: no controle, a mira ocupa a
			// tela inteira e atravessa parede, porque quem escolhe o alvo é o
			// jogador e não a linha de visão do projétil.
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.damage = 34;

			Item.DamageType = DamageClass.Magic;

			// Zero, e isso é o desenho: quem não tem mana ainda invoca, e quem
			// tem mana cheia não invoca mais por isso. O preço é vida.
			Item.mana = 0;

			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.noMelee = true;

			// Um clique, uma invocação. Com autoReuse, segurar o botão com vida
			// baixa viraria uma hemorragia silenciosa.
			Item.autoReuse = false;

			Item.knockBack = 3f;
			Item.value = Item.buyPrice(gold: 8);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item44;

			// O Shoot decide o tipo de verdade; este é só o padrão para o caso de
			// algum caminho do jogo spawnar sem passar pelo Shoot.
			Item.shoot = ModContent.ProjectileType<MortoEsquecido>();
			Item.shootSpeed = 0f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2) {
				Ciclar(player);

				// true: a alternância consumiu o clique. Se devolvesse null, o
				// jogo seguiria para o Shoot e o botão direito invocaria junto.
				return true;
			}

			return null;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source,
			Vector2 position, Vector2 velocity, int type, int damage, float knockBack) {

			if (player.altFunctionUse == 2)
				return false;   // o botão direito já fez o trabalho dele no UseItem

			// Só o dono decide e cobra. O ItemCheck roda nas outras máquinas
			// também, e sem este portão cada cliente spawnaria um Esquecido e
			// descontaria 10 de vida do MESMO jogador.
			if (player.whoAmI != Main.myPlayer)
				return false;

			// Teto primeiro: é a recusa mais barata e a mais fácil de entender.
			if (EsquecidoMinion.ContarVivos(player) >= MaxVivos) {
				Recusar(player, "Mods.EcosDoAbismo.Items.CajadoDosEsquecidos.Limite");
				return false;
			}

			// Portão ESTRITO: exige mais que o custo, não mais-ou-igual. Com
			// exatamente 10 de vida o desconto zeraria a vida e mataria o
			// jogador no próprio clique de invocar.
			if (player.statLife <= CustoDeVida) {
				Recusar(player, "Mods.EcosDoAbismo.Items.CajadoDosEsquecidos.SemVida");
				return false;
			}

			int escolhido = NecromantePlayer.Get(player).EsquecidoEscolhido;

			// O custo é cobrado ANTES do spawn, e não depois: o spawn sempre dá
			// certo, mas se algum dia deixar de dar, é melhor o jogador ter
			// perdido vida sem bicho do que ter ganhado bicho de graça.
			player.statLife -= CustoDeVida;
			CombatText.NewText(player.Hitbox, new Color(198, 46, 62), "-" + CustoDeVida);

			Vector2 onde = player.Center + new Vector2(Main.rand.NextFloat(-40f, 40f), -16f);

			Projectile.NewProjectile(source, onde, Vector2.Zero, TipoDe(escolhido), damage, knockBack, player.whoAmI);

			Ritual(onde);

			return false;
		}

		/// <summary>A cerimônia de erguer: um anel que abre no chão e um sopro frio.</summary>
		private static void Ritual(Vector2 onde) {
			Fx.Ring(onde, 30f, 12, DustID.BlueCrystalShard, 2.4f);
			Fx.Burst(onde, 24f, 12, DustID.Shadowflame, 3.2f);
			Lighting.AddLight(onde, 0.26f, 0.42f, 0.56f);

			if (Main.netMode != NetmodeID.Server)
				SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.6f, Pitch = -0.35f, MaxInstances = 3 }, onde);
		}

		/// <summary>A recusa precisa ser visível: sem isto o clique não faz nada e
		/// o jogador acha que a arma quebrou.</summary>
		private static void Recusar(Player player, string chave) {
			CombatText.NewText(player.Hitbox, new Color(180, 170, 190), Language.GetTextValue(chave));

			if (Main.netMode != NetmodeID.Server)
				SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.5f, Pitch = -0.5f, MaxInstances = 3 },
					player.Center);
		}

		/// <summary>Gira o escolhido e avisa qual passou a ser.</summary>
		private static void Ciclar(Player player) {
			NecromantePlayer esc = NecromantePlayer.Get(player);
			esc.EsquecidoEscolhido = (esc.EsquecidoEscolhido + 1) % Chaves.Length;

			string nome = Language.GetTextValue("Mods.EcosDoAbismo.Projectiles." + Chaves[esc.EsquecidoEscolhido] + ".DisplayName");
			CombatText.NewText(player.Hitbox, new Color(150, 200, 224), nome);

			if (Main.netMode != NetmodeID.Server)
				SoundEngine.PlaySound(SoundID.MenuTick);
		}

		/// <summary>Índice escolhido → tipo de projétil. É este interruptor, e não
		/// o <c>Item.shoot</c>, que decide o bicho.</summary>
		private static int TipoDe(int escolhido) {
			switch (escolhido) {
				case 1:
					return ModContent.ProjectileType<EspectroEsquecido>();
				case 2:
					return ModContent.ProjectileType<CampeaoEsquecido>();
				default:
					return ModContent.ProjectileType<MortoEsquecido>();
			}
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<FragmentoDoVazio>(16)
				.AddIngredient<PedraAbissal>(8)
				.AddIngredient(ItemID.Bone, 30)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
