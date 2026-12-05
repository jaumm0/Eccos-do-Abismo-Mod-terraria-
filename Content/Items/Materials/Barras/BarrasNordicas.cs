using EcosDoAbismo.Content.Items.Materials;
using EcosDoAbismo.Content.Items.Placeable.BiomaNordico;
using EcosDoAbismo.Content.Tiles.Forjas;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials.Barras
{
	/// <summary>
	/// Barras dos minérios nórdicos. Só as forjas nórdicas derretem esses minérios (a fornalha comum não serve), e cada
	/// nível de minério pede uma forja melhor — a mais forte derrete tudo o que as de baixo derretem:
	///   Forja Nórdica → níveis 1–2 (Estanho, Magnetita, Âmbar, Frostbite)
	///   Forja Rúnica  → nível 3–4 (Mangnita Azul, Azul Brilhante)
	///   Forja Glacial → nível 5 (Prata Glacial, Rubi de Brasa, Ametista Rúnica, Esmeralda Nórdica)
	///   Forja de Odin → nível 6 (Rosa Fluorescente)
	/// </summary>
	public abstract class BarraNordica : ModItem
	{
		protected abstract int Minerio { get; }
		protected virtual int Quantos => 3;
		protected abstract int Forja { get; }
		protected virtual int Raridade => ItemRarityID.Orange;
		protected virtual int Prata => 40;

		public override void SetStaticDefaults() { Item.ResearchUnlockCount = 25; ItemID.Sets.SortingPriorityMaterials[Type] = 61; }
		public override void SetDefaults() {
			Item.width = 30; Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = Raridade;
			Item.value = Item.sellPrice(silver: Prata);
		}
		public override void AddRecipes() => CreateRecipe().AddIngredient(Minerio, Quantos).AddTile(Forja).Register();
	}

	// nível 1–2: Forja Nórdica
	public class BarraDeEstanhoNordico : BarraNordica { protected override int Minerio => ModContent.ItemType<EstanhoNordico>(); protected override int Forja => ModContent.TileType<ForjaNordicaTile>(); protected override int Raridade => ItemRarityID.White; protected override int Prata => 6; }
	public class BarraDeMagnetita : BarraNordica { protected override int Minerio => ModContent.ItemType<Magnetita>(); protected override int Forja => ModContent.TileType<ForjaNordicaTile>(); protected override int Raridade => ItemRarityID.White; protected override int Prata => 5; }
	public class BarraDeAmbarNordico : BarraNordica { protected override int Minerio => ModContent.ItemType<AmbarNordico>(); protected override int Forja => ModContent.TileType<ForjaNordicaTile>(); protected override int Raridade => ItemRarityID.Blue; protected override int Prata => 12; }
	public class BarraDeFrostbite : BarraNordica { protected override int Minerio => ModContent.ItemType<Frostbite>(); protected override int Forja => ModContent.TileType<ForjaNordicaTile>(); protected override int Raridade => ItemRarityID.Blue; protected override int Prata => 12; }
	// nível 3–4: Forja Rúnica
	public class BarraDeMangnitaAzul : BarraNordica { protected override int Minerio => ModContent.ItemType<MangnitaAzul>(); protected override int Quantos => 4; protected override int Forja => ModContent.TileType<ForjaRunicaTile>(); protected override int Raridade => ItemRarityID.Blue; protected override int Prata => 18; }
	public class BarraAzulBrilhante : BarraNordica { protected override int Minerio => ModContent.ItemType<MinerioAzulBrilhante>(); protected override int Quantos => 4; protected override int Forja => ModContent.TileType<ForjaRunicaTile>(); protected override int Raridade => ItemRarityID.Green; protected override int Prata => 25; }
	// nível 5: Forja Glacial
	public class BarraDePrataGlacial : BarraNordica { protected override int Minerio => ModContent.ItemType<PrataGlacial>(); protected override int Forja => ModContent.TileType<ForjaGlacialTile>(); }
	public class BarraDeRubiDeBrasa : BarraNordica { protected override int Minerio => ModContent.ItemType<RubiDeBrasa>(); protected override int Forja => ModContent.TileType<ForjaGlacialTile>(); }
	public class BarraDeAmetistaRunica : BarraNordica { protected override int Minerio => ModContent.ItemType<AmetistaRunica>(); protected override int Forja => ModContent.TileType<ForjaGlacialTile>(); }
	public class BarraDeEsmeraldaNordica : BarraNordica { protected override int Minerio => ModContent.ItemType<MinerioCriptonita>(); protected override int Forja => ModContent.TileType<ForjaGlacialTile>(); }
	// nível 6: Forja de Odin
	public class BarraRosaFluorescente : BarraNordica { protected override int Minerio => ModContent.ItemType<MinerioRosaFluorescente>(); protected override int Quantos => 4; protected override int Forja => ModContent.TileType<ForjaDeOdinTile>(); protected override int Raridade => ItemRarityID.Pink; protected override int Prata => 80; }
}
