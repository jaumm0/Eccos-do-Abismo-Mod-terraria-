using Terraria.ModLoader;

namespace EcosDoAbismo.Content.DamageClasses
{
	/// <summary>
	/// Dano Rúnico: a classe nova do Ecos do Abismo. Armas rúnicas gravam runas no mundo que armam e explodem.
	/// Recebe os bônus genéricos (de "todo dano"), mas não os de outras classes.
	/// </summary>
	public class DanoRunico : DamageClass
	{
		public override StatInheritanceData GetModifierInheritance(DamageClass damageClass) =>
			damageClass == Generic ? StatInheritanceData.Full : StatInheritanceData.None;

		public override bool GetEffectInheritance(DamageClass damageClass) => false;
	}
}
