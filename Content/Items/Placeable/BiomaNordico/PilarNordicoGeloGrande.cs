using EcosDoAbismo.Content.Tiles.BiomaNordico;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.BiomaNordico
{
	/// <summary>
	/// Pilar Nórdico de Gelo Grande (item): pilar decorativo 2x4 com fuste de
	/// gelo luminescente — a versão imponente da família de gelo. 1 bloco de
	/// apoio basta; quebra de volta inteiro.
	/// Arte original veio em 32x50; encaixada em 32x64 (altura no grid 16px).
	/// </summary>
	public class PilarNordicoGeloGrande : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<PilarNordicoGeloGrandeTile>());
			Item.width = 16;
			Item.height = 32;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 120);
		}
	}
}