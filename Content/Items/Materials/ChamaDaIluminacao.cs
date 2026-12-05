using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Chama da Iluminação: fogo que queima sem consumir — um pedaço do despertar
	/// do Buda, mantido aceso dentro de si mesmo.
	/// </summary>
	public class ChamaDaIluminacao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 10;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
		}
	}
}