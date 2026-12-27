using Terraria;
using Terraria.Localization;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// How an elemental weapon wants to be played. All of them have the same base power (see <see cref="ElementalArm.BaseDamage"/>);
	/// a style only moves it around: one thing gets better, another a little worse.
	/// </summary>
	public enum ArmStyle
	{
		Duelist, Flurry, Crusher, Charger, Diver, Guardian,
		Barrage, Sniper, Volley,
		Caller, Finisher, Reactor, Mender,
	}

	public static class ArmStyles
	{
		/// <summary>Damage bonus for one kind of attack. Goes by the weapon that made it, so it also holds after switching.</summary>
		public static float Tilt(ArmStyle style, Attack kind) => (style, kind) switch {
			(ArmStyle.Flurry or ArmStyle.Barrage or ArmStyle.Volley, Attack.Normal) => 0.15f,
			(ArmStyle.Flurry or ArmStyle.Barrage or ArmStyle.Volley, Attack.Charged) => -0.15f,
			(ArmStyle.Duelist, Attack.Skill) => -0.1f,
			(ArmStyle.Crusher, Attack.Charged) => -0.1f,
			(ArmStyle.Charger, Attack.Charged) => 0.2f,
			(ArmStyle.Charger, Attack.Normal) => -0.1f,
			(ArmStyle.Diver, Attack.Plunge) => 0.4f,
			(ArmStyle.Diver, Attack.Charged) => -0.15f,
			(ArmStyle.Guardian, Attack.Burst) => -0.1f,
			(ArmStyle.Sniper, Attack.Charged) => 0.2f,
			(ArmStyle.Sniper, Attack.Normal) => -0.2f,
			(ArmStyle.Caller, Attack.Skill) => 0.2f,
			(ArmStyle.Caller, Attack.Normal) => -0.1f,
			(ArmStyle.Finisher, Attack.Burst) => 0.2f,
			(ArmStyle.Finisher, Attack.Normal) => -0.1f,
			(ArmStyle.Reactor, Attack.Charged) => -0.15f,
			(ArmStyle.Mender, not Attack.Reaction) => -0.1f,
			_ => 0f,
		};

		public static int Crit(ArmStyle style) => style switch { ArmStyle.Duelist => 12, ArmStyle.Sniper => 8, _ => 0 };
		/// <summary>Enemy defense its hits ignore.</summary>
		public static int Pierce(ArmStyle style) => style == ArmStyle.Crusher ? 12 : 0;

		/// <summary>What a style does while the weapon is in your hand.</summary>
		public static void Hold(ArmStyle style, Player p, ElementPlayer e) {
			switch (style) {
				case ArmStyle.Guardian:
					p.statDefense += 10;
					e.shieldStrength += 0.25f;
					break;
				case ArmStyle.Reactor: e.mastery += 80f; break;
				case ArmStyle.Mender: e.healing += 0.25f; break;
			}
		}

		public static string Describe(ArmStyle style) => Language.GetTextValue("Mods.NotOriginal.Elements.Style." + style);
	}
}
