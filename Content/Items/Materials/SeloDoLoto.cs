using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Selo do Lótus: marca espiritual que o Buda deixa em quem toca. Sela e
	/// ancora a compaixão — ingrediente central do Orbe da Compaixão.
	/// </summary>
	public class SeloDoLoto : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 10;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 4);
		}
	}
}