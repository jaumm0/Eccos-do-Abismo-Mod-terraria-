using EcosDoAbismo.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Coração do Buda: o coração-lótus, fecho da linha celestial. Forjado com
	/// Núcleo, Semente e Olho, bate no ritmo da compaixão — protege, cura e
	/// ilumina ao mesmo tempo.
	/// </summary>
	public class CoracaoDoBuda : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 12);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Generic) += 0.1f;
			player.lifeRegen += 3;
			player.endurance += 0.1f; // 10% de redução de dano
			player.manaRegenBonus += 20;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<NucleoDaIluminacao>(1)
				.AddIngredient<SementeDoLoto>(1)
				.AddIngredient<OlhoCelestial>(1)
				.AddIngredient<AlmaDoBudaCelestial>(3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}