using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Materials
{
	/// <summary>
	/// Alma do Fenrir: a fúria do lobo do Ragnarok condensada em gelem. Forja
	/// do inverno eterno — arma e receitas que beberam do uivo.
	/// </summary>
	public class AlmaDoFenrir : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 2);
		}
	}
}