using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Alma do Buda Celestial: a chama da serenidade que não apagou com a
	/// queda. Material raro para as receitas finais da luz.
	/// </summary>
	public class AlmaDoBudaCelestial : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 5;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 2);
		}
	}
}