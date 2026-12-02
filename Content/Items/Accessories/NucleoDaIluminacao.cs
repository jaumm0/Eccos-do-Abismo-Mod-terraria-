using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Items.Accessories
{
	/// <summary>
	/// Núcleo da Iluminação: anel de luz condensada que gira ao redor de quem
	/// o carrega. Afia o corpo e a mente — dano e crítico.
	/// </summary>
	public class NucleoDaIluminacao : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 6);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetDamage(DamageClass.Generic) += 0.08f;
			player.GetCritChance(DamageClass.Generic) += 8f;

			// O núcleo ilumina ao redor do jogador.
			Lighting.AddLight(player.Center, 0.6f, 0.5f, 0.2f);
		}
	}
}