using EcosDoAbismo.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>
	/// Bloco Da Iluminação (item): a mandala entalhada dos núcleos das ilhas.
	/// Luminoso por natureza — um farol sereno para qualquer construção.
	/// </summary>
	public class BlocoDaIluminacao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
			Item.DefaultToPlaceableTile(ModContent.TileType<BlocoDaIluminacaoTile>());
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}