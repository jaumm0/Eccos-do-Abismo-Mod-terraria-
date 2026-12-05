using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Materials.Barras;
using EcosDoAbismo.Content.Items.Placeable.BiomaNordico;
using EcosDoAbismo.Content.Tiles.Forjas;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Placeable.Forjas
{
	/// <summary>As quatro forjas, cada uma feita a partir da anterior (a progressão das barras nórdicas).</summary>
	public abstract class ForjaItem : ModItem
	{
		protected abstract int Tile { get; }
		protected abstract int Raridade { get; }
		protected abstract int Ouro { get; }
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 1;
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(Tile);
			Item.width = 48; Item.height = 48;
			Item.rare = Raridade;
			Item.value = Item.sellPrice(gold: Ouro);
		}
	}

	public class ForjaNordica : ForjaItem
	{
		protected override int Tile => ModContent.TileType<ForjaNordicaTile>();
		protected override int Raridade => ItemRarityID.White;
		protected override int Ouro => 0;
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<PedraNordica>(), 20)
			.AddIngredient(ModContent.ItemType<EstanhoNordico>(), 10)
			.AddIngredient(ItemID.Torch, 4)
			.AddTile(TileID.WorkBenches).Register();
	}

	public class ForjaRunica : ForjaItem
	{
		protected override int Tile => ModContent.TileType<ForjaRunicaTile>();
		protected override int Raridade => ItemRarityID.Blue;
		protected override int Ouro => 1;
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<ForjaNordica>())
			.AddIngredient(ModContent.ItemType<BarraDeAmbarNordico>(), 10)
			.AddIngredient(ModContent.ItemType<BarraDeFrostbite>(), 10)
			.AddIngredient(ModContent.ItemType<PedraNordicaEscura>(), 15)
			.AddIngredient(ModContent.ItemType<MangnitaAzul>(), 10)
			.AddTile(TileID.Anvils).Register();
	}

	public class ForjaGlacial : ForjaItem
	{
		protected override int Tile => ModContent.TileType<ForjaGlacialTile>();
		protected override int Raridade => ItemRarityID.Green;
		protected override int Ouro => 3;
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<ForjaRunica>())
			.AddIngredient(ModContent.ItemType<BarraDeMangnitaAzul>(), 12)
			.AddIngredient(ModContent.ItemType<BarraAzulBrilhante>(), 10)
			.AddIngredient(ModContent.ItemType<GeloNordico>(), 20)
			.AddTile(TileID.Anvils).Register();
	}

	public class ForjaDeOdin : ForjaItem
	{
		protected override int Tile => ModContent.TileType<ForjaDeOdinTile>();
		protected override int Raridade => ItemRarityID.Pink;
		protected override int Ouro => 8;
		public override void AddRecipes() => CreateRecipe()
			.AddIngredient(ModContent.ItemType<ForjaGlacial>())
			.AddIngredient(ModContent.ItemType<BarraDePrataGlacial>(), 8)
			.AddIngredient(ModContent.ItemType<BarraDeRubiDeBrasa>(), 8)
			.AddIngredient(ModContent.ItemType<BarraDeAmetistaRunica>(), 8)
			.AddIngredient(ModContent.ItemType<BarraDeEsmeraldaNordica>(), 8)
			.AddIngredient(ItemID.SoulofLight, 10)
			.AddIngredient(ItemID.SoulofNight, 10)
			.AddTile(TileID.MythrilAnvil).Register();
	}
}
