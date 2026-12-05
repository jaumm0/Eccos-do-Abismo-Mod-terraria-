using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Seda do Vazio: fio tecido pela Rainha. Material da cadeia hardmode —
	/// alimenta invocações e (mais adiante) equipamentos.
	/// </summary>
	public class SedaDoVazio : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(silver: 12);
		}
	}
}