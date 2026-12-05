using EcosDoAbismo.Content.Items.BossItems;
using EcosDoAbismo.Content.Items.Materials;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Weapons.Melee
{
	/// <summary>
	/// Presa de Fenrir (Melee): a presa-forja arrancada do próprio lobo.
	/// Golpes largos e pesados que congelam quem toca — o inverno eterno
	/// nas mãos de quem derrubou o lobo.
	/// </summary>
	public class PresaDeFenrir : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 52;

			Item.DamageType = DamageClass.Melee;
			Item.damage = 98;
			Item.crit = 6;
			Item.knockBack = 8f;

			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.autoReuse = true;

			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			// O toque da presa queima de frio: queimadura de gelo garantida.
			target.AddBuff(BuffID.Frostburn2, 180);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<AlmaDoFenrir>(10)
				.AddIngredient<FragmentoDoVazio>(20)
				.AddTile(TileID.DemonAltar)
				.Register();
		}
	}
}