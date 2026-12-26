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
	/// <summary>Ice greatsword of a dancer. Collects every slight against it, and settles them all at once.</summary>
	public class WintersGrudge : ElementalArm
	{
		public override Element Element => Element.Ice;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 145;
		protected override int Speed => 32;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 5f;
		protected override float BurstCooldown => 20f;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Spin, 1.3f, Attack.Charged, 36);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (!down) {
				s.skill = Cool(p, SkillCooldown);
				s.stacks = Math.Min(2, s.stacks + 1);
				Swing(p, aim, SwingMode.Up, 1.5f, Attack.Skill, 22, 1.1f, Element, true);
				return;
			}
			s.skill = Cool(p, SkillCooldown + 5f);
			bool full = s.stacks >= 2;
			s.stacks = 0;
			Swing(p, aim, SwingMode.Spin, 2.6f, Attack.Skill, 26, 1.2f, Element, true);
			foreach (NPC n in Near(p.Center, 10f)) ElementNPC.Of(n).brittle = 480;
			if (full) Later(p, 26, () => Blast(p, p.Center + aim * 60f, 6f, 2f, Attack.Skill, Element.None, 6f));
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 9f, 2.5f, Attack.Burst, Element, 6f);
			Summon<GrudgeBlade>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			s.skill = 0;
			s.stacks = Math.Min(2, s.stacks + 1);
			Sound(SoundID.Item28, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			p.statDefense += 12 * s.stacks;
			E(p).element[(int)Element.None] += 0.25f;
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			if (Find<GrudgeBlade>(p) is { } blade) blade.stored = Math.Min(30, blade.stored + 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddIngredient<StarlitPlume>(8).AddIngredient(ItemID.BeetleHusk, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
