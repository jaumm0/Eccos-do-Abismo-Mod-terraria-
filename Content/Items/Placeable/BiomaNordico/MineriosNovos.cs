using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	public abstract class MinerioNordicoItem : ModItem
	{
		protected abstract int Tile { get; }
		protected virtual int Raridade => ItemRarityID.Orange;
		public override void SetStaticDefaults() { Item.ResearchUnlockCount = 100; ItemID.Sets.SortingPriorityMaterials[Type] = 60; }
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(Tile);
			Item.width = Item.height = 16;
			Item.rare = Raridade;
			Item.value = Item.sellPrice(silver: 12);
		}
	}

	public class PrataGlacial : MinerioNordicoItem { protected override int Tile => ModContent.TileType<PrataGlacialTile>(); }
	public class RubiDeBrasa : MinerioNordicoItem { protected override int Tile => ModContent.TileType<RubiDeBrasaTile>(); }
	public class AmetistaRunica : MinerioNordicoItem { protected override int Tile => ModContent.TileType<AmetistaRunicaTile>(); }
}
