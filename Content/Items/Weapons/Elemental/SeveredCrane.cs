using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Content.Buffs.Elements;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Content.Items.Weapons.Elemental
{
	/// <summary>Ice spear of an exorcist: lends its cold to every Ice weapon you carry.</summary>
	public class SeveredCrane : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Spear;
		protected override int Damage => 46;
		protected override int Speed => 21;
		protected override int Rarity => ItemRarityID.LightPurple;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 20f;
		protected override int ChargedMana => 10;

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			p.velocity = aim * 11f;
			Swing(p, aim, SwingMode.Thrust, 1.5f, Attack.Charged, reach: 1.1f);
		}

		protected override bool SkillReady(Player p, ArmState s) => s.skill <= 0 || C(p, 1) && s.clock[1] <= 0;

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			int cool = Cool(p, down ? 15f : SkillCooldown);
			if (s.skill <= 0) s.skill = cool;
			else s.clock[1] = cool;
			ElementPlayer e = E(p);
			float more = 1f + 0.05f * s.count[4];
			s.count[4] = 0;
			e.quills = down ? 7 : 5;
			e.quillTime = down ? 900 : 600;
			e.quillPower = Power(p);
			s.stacks = down ? 1 : 0;
			s.time2 = down ? 900 : 600;
			if (down) Blast(p, p.Center, 9f, 2.2f * more, Attack.Skill, Element, 5f);
			else {
				p.velocity = aim * 15f;
				p.SetImmuneTimeForAllTypes(12);
				Swing(p, aim, SwingMode.Thrust, 1.7f * more, Attack.Skill, 18, 1.2f, Element, true);
			}
			Sound(SoundID.Item28, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, QuietRite.Radius, 1.6f, Attack.Burst, Element, 2f);
			Summon<QuietRite>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.time2 <= 0) return;
			ElementPlayer e = E(p);
			if (s.stacks == 0) {
				e.attack[(int)Attack.Skill] += 0.15f;
				e.attack[(int)Attack.Burst] += 0.15f;
				return;
			}
			e.attack[(int)Attack.Normal] += 0.15f;
			e.attack[(int)Attack.Charged] += 0.15f;
			e.attack[(int)Attack.Plunge] += 0.15f;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (E(p).quills, 7);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.Feather, 12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
