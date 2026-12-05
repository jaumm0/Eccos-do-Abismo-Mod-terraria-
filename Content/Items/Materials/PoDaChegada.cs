using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Pó Da Chegada: poeira viva extraída da Cicatriz — cristais e criaturas
	/// do bioma pós-Colosso. Matéria-prima das armas do fim do mid-game.
	/// </summary>
	public class PoDaChegada : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 20);
		}
	}
}