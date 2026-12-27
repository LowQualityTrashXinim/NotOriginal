using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Buffs.Elements
{
	/// <summary>Shows a counter of <see cref="ElementPlayer"/>, which keeps the time right. The buff itself does nothing.</summary>
	public abstract class ElementCounter : ModBuff
	{
		protected virtual bool Bad => false;

		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.debuff[Type] = Bad;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = Bad;
		}

		public override bool RightClick(int buffIndex) => false;
	}

	/// <summary>The held elemental weapon's skill is on cooldown.</summary>
	public class SkillRest : ElementCounter
	{
		protected override bool Bad => true;
	}

	/// <summary>The held elemental weapon's burst is on cooldown.</summary>
	public class BurstRest : ElementCounter
	{
		protected override bool Bad => true;
	}

	/// <summary>The held elemental weapon's stance. The weapon says what it does.</summary>
	public class ArmStance : ElementCounter
	{
		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			if (Main.LocalPlayer.GetModPlayer<ElementPlayer>().Held is ElementalArm arm) tip = Language.GetTextValue(arm is StarArm ? "Mods.NotOriginal.Elements.PassiveOn" : $"Mods.NotOriginal.Items.{arm.Name}.Stance");
		}
	}

	/// <summary>A shield from a crystal shard, a skill or an artifact.</summary>
	public class ElementShield : ElementCounter
	{
		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			ElementPlayer e = Main.LocalPlayer.GetModPlayer<ElementPlayer>();
			tip = string.Format(tip, e.shield, e.shieldMax);
		}
	}

	/// <summary>Bond of Life: healing from elemental weapons is taken by it first.</summary>
	public class LifeBond : ElementCounter
	{
		protected override bool Bad => true;

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) => tip = string.Format(tip, Main.LocalPlayer.GetModPlayer<ElementPlayer>().bond);
	}

	/// <summary>The stage of Encore of Tears: every change of your life adds damage.</summary>
	public class Fanfare : ElementCounter
	{
		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) => tip = string.Format(tip, (int)(Main.LocalPlayer.GetModPlayer<ElementPlayer>().fanfare * 100f));
	}
}
