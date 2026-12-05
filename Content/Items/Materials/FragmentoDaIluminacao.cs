using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Fragmento da Iluminação: estilhaço da luz que o Buda Celestial espalha.
	/// Material dourado do fim da linha — deixa de cair dele e do seu saco.
	/// </summary>
	public class FragmentoDaIluminacao : ModItem
	{
		public override void SetStaticDefaults() {
			// Custo de pesquisa do Modo Jornada (materiais pedem mais copias).
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 18;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}