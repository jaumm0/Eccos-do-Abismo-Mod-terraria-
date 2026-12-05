using EcosDoAbismo.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable
{
	/// <summary>Item de bloco do Vidro Vivo (Jardim Adormecido).</summary>
	public class VidroVivo : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;

			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 10;
			Item.useAnimation = 15;
			Item.useTurn = true;
			Item.autoReuse = true;

			Item.createTile = ModContent.TileType<VidroVivoTile>();
			Item.rare = ItemRarityID.White;
			Item.value = Item.buyPrice(copper: 15);
		}
	}
}