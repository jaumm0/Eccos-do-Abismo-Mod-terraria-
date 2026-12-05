using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Fragmento do Vazio: material base do mod. Deixa de cair do Guardiao
	/// Esquecido, dos inimigos do Abismo e dos Cristais do Vazio.
	/// </summary>
	public class FragmentoDoVazio : ModItem
	{
		public override void SetStaticDefaults() {
			// Custo de pesquisa do Modo Jornada (materiais pedem mais copias).
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 18;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(silver: 30);
		}
	}
}