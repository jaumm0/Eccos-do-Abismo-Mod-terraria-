using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Minério Celestial: ouro cristalizado pela serenidade do Buda.
	/// Material pós-chefe — ainda sem receitas próprias, reservado para
	/// futuras forjas do Jardim.
	/// </summary>
	public class MinerioCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(silver: 30);
		}
	}
}