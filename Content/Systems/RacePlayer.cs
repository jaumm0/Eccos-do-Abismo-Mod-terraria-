using EcosDoAbismo.Common.Races;
using Terraria;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace EcosDoAbismo.Content.Systems
{
	/// <summary>
	/// ModPlayer das raças do Rito da Primeira Voz. A escolha acontece uma única
	/// vez, na Estátua Quebrada (UI de ritual — <see cref="RitualSystem"/>), e é
	/// persistida com o jogador.
	///
	/// Efeitos (aplicados em ResetEffects, por frame — padrão vanilla-safe):
	///   Resonante: +20 mana máx, +2 regen de mana           (voz do Eco)
	///   Aurora:    +10% vel. de movimento, +1 regen de vida  (luz que anda)
	///   Profunda:  +100 de ar, +25% vel. de nado             (corpo das funduras)
	///   Cindida:   +10% dano global, -10% vida máx           (vaso rachado)
	///   Engrenada: +3 defesa, +15% vel. de mineração         (carne de máquina)
	/// </summary>
	public class RacePlayer : ModPlayer
	{
		/// <summary>Raça escolhida (ver <see cref="Races"/>). 0 = ritual pendente.</summary>
		public int RaceId = Races.None;

		public bool HasRace => RaceId != Races.None;

		public override void ResetEffects() {
			switch (RaceId) {
				case Races.Resonante:
					Player.statManaMax2 += 20;
					Player.manaRegenBonus += 2;
					break;

				case Races.Aurora:
					Player.moveSpeed += 0.10f;
					Player.lifeRegen += 1;
					break;

				case Races.Profunda:
					Player.breathMax += 100;
					break;

				case Races.Cindida:
					Player.GetDamage(DamageClass.Generic) += 0.10f;
					break;

				case Races.Engrenada:
					Player.statDefense += 3;
					Player.pickSpeed -= 0.15f;
					break;
			}
		}

		public override void PostUpdateMiscEffects() {
			// Cindida: a fenda leva um pedaço de cada vez — vida máxima reduzida.
			if (RaceId == Races.Cindida)
				Player.statLifeMax2 -= Player.statLifeMax2 / 10;

			// Profunda: a água é parente — regenera nela.
			if (RaceId == Races.Profunda && Player.wet)
				Player.lifeRegen += 4;
		}

		public static RacePlayer Get(Player player) => player.GetModPlayer<RacePlayer>();

		public override void SaveData(Terraria.ModLoader.IO.TagCompound tag) {
			tag["raceId"] = RaceId;
		}

		public override void LoadData(Terraria.ModLoader.IO.TagCompound tag) {
			RaceId = tag.GetInt("raceId");
		}
	}
}