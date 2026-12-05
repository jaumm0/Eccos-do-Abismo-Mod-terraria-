using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Estilhaço Solar: farpa do sol que o Buda carrega. Forja as lâminas e
	/// pontas da linha celestial.
	/// </summary>
	public class EstilhacoSolar : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 3);
		}
	}
}