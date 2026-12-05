using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Lótus Eterno: flor que floresce na luz do Buda e nunca murcha. Drop do
	/// boss; o coração dos artefatos de compaixão.
	/// </summary>
	public class LotoEterno : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 10;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
		}
	}
}