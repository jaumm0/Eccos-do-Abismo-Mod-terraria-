using Terraria;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Particles
{
	public class OdinFeatherDust : ModDust
	{
		public override void OnSpawn(Dust dust) {
			dust.scale = .85f;
			dust.noGravity = true;
		}

		public override bool Update(Dust dust) {
			dust.position += dust.velocity;
			dust.velocity.X *= .97f;
			dust.velocity.Y += .035f;
			dust.rotation += .12f;
			dust.scale *= .95f;
			dust.active = dust.scale > .14f;
			return false;
		}
	}
}
