using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Fragmento da Origem: relíquia final do mod, deixada para tras no local
	/// onde A Origem morre. "Ele ainda esta vivo."
	/// </summary>
	public class FragmentoDaOrigem : ModItem
	{
		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 99;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 10);
		}
	}
}