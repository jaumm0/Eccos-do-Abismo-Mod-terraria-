using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Tiles
{
	/// <summary>
	/// Parede de Pedra Abissal: fundo do bioma Abismo, gerada no mundo.
	/// Fecha visualmente a região — dentro dela a escuridão parece contenida.
	/// </summary>
	public class PedraAbissalWall : ModWall
	{
		public override void SetStaticDefaults() {
			Main.wallHouse[Type] = false;
			AddMapEntry(new Color(24, 16, 34));

			DustType = DustID.Stone;
			HitSound = SoundID.Tink;
		}
	}
}