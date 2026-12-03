using EcosDoAbismo.Content.Items.Eirik;
using EcosDoAbismo.Content.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EcosDoAbismo.Content.Buffs
{
	public abstract class EirikBuff : ModBuff
	{
		protected abstract string SourceItem { get; }
		protected int Power => ((EirikWare)Mod.Find<ModItem>(SourceItem)).Power;
		public override string Texture => this is AgedMeadBuff or EirikEnduranceBuff or EirikWardBuff
			? "EcosDoAbismo/Content/Items/Eirik/" + SourceItem : base.Texture;
	}

	public abstract class MeadBuff : EirikBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			if (SourceItem == "HidromelDoViajante" && player.HasBuff(ModContent.BuffType<AgedMeadBuff>()))
				return;
			player.lifeRegen += (int)System.Math.Round(Power * .4f);
			player.GetModPlayer<EirikEquipmentPlayer>().ManaRegenBonusPercent += Power;
		}
	}

	public class TravelerMeadBuff : MeadBuff { protected override string SourceItem => "HidromelDoViajante"; }
	public class AgedMeadBuff : MeadBuff { protected override string SourceItem => "HidromelEnvelhecido"; }

	public class EirikWindBuff : EirikBuff
	{
		protected override string SourceItem => "PocaoDoVento";
		public override void Update(Player player, ref int buffIndex) {
			player.moveSpeed += Power / 100f;
			player.GetModPlayer<EirikEquipmentPlayer>().AccelerationBonusPercent += 10;
		}
	}
	public class EirikResistanceBuff : EirikBuff
	{
		protected override string SourceItem => "PocaoDaResistencia";
		public override void Update(Player player, ref int buffIndex) => player.statDefense += Power;
	}
	public class EirikFuryBuff : EirikBuff
	{
		protected override string SourceItem => "PocaoDaFuria";
		public override void Update(Player player, ref int buffIndex) {
			int vanilla = player.HasBuff(BuffID.Wrath) ? 10 : 0;
			player.GetDamage(DamageClass.Generic) += System.Math.Max(0, Power - vanilla) / 100f;
		}
	}
	public class EirikEnduranceBuff : EirikBuff
	{
		protected override string SourceItem => "PocaoDaImortalidade";
		public override void Update(Player player, ref int buffIndex) => player.endurance += Power / 100f;
	}
	public class EirikWardBuff : EirikBuff
	{
		protected override string SourceItem => "PedraDeVigia";
		public override void Update(Player player, ref int buffIndex) => player.statDefense += Power;
	}
	public class EirikBannerBuff : EirikBuff
	{
		protected override string SourceItem => "EstandarteNordico";
		public override void Update(Player player, ref int buffIndex) {
			player.GetDamage(DamageClass.Generic) += Power / 100f;
			player.statDefense += 2;
		}
	}

	public class EirikCampfireBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			player.lifeRegen += 4;
			player.GetModPlayer<EirikEquipmentPlayer>().ManaRegenBonusPercent += 10;
		}
	}
}
