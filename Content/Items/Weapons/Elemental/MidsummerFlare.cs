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
	/// <summary>Fire bow that shoots fireworks, and gets hotter the longer the show goes on.</summary>
	public class MidsummerFlare : ElementalArm
	{
		public override Element Element => Element.Fire;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 46;
		protected override int Speed => 14;
		protected override int Rarity => ItemRarityID.Pink;
		protected override float SkillCooldown => 14f;
		protected override float BurstCooldown => 16f;
		protected override float ChargedTime => 2.0f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			bool lit = s.stance > 0;
			Bolt(p, p.MountedCenter + aim * 20f, aim.RotatedByRandom(0.03f) * 15f, (step == 4 ? 1.3f : 1f) * (lit ? 1.4f : 1f), Attack.Normal, Infusion(p, s), Look.Arrow, Fly.Arrow, lit && step == 4 ? 2.5f : 0f, 0.4f);
			if (lit && C(p, 6) && Main.rand.NextBool()) Bolt(p, p.MountedCenter, aim.RotatedByRandom(0.8f) * 10f, 0.6f, Attack.Normal, Element, Look.Cracker, Fly.Homing);
		}

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 1.6f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true);
			for (int i = -1; i <= 1; i++) Bolt(p, p.MountedCenter, aim.RotatedBy(i * 0.6f) * 10f, 0.5f, Attack.Charged, Element, Look.Cracker, Fly.Homing);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			s.skill = Cool(p, SkillCooldown);
			s.stance = 600;
			s.stacks = 0;
			Sound(SoundID.Item45, p.Center);
			for (int i = 0; i < 20; i++) Dust.NewDustPerfect(p.Center, DustID.Torch, Main.rand.NextVector2CircularEdge(5f, 5f), 0, default, 1.6f).noGravity = true;
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) E(p).element[(int)Element.Fire] += 0.02f * s.stacks;
			if (s.clock[2] > 0) E(p).element[(int)Element.Fire] += 0.25f;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 45f);
			Sound(SoundID.Item92, p.Center);
			Later(p, 12, () => {
				Blast(p, at, 7f, 2.8f, Attack.Burst, Element, 7f);
				if (Near(at, 10f) is { Count: > 0 } near) near[0].GetGlobalNPC<ArmMarks>().Light(p, C(p, 1) ? 900 : 600, Power(p), Type);
			});
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (s.stance > 0 && shot.kind == Attack.Normal) s.stacks = Math.Min(10, s.stacks + 1);
			if (hit.Crit && shot.element == Element && C(p, 2)) s.clock[2] = 360;
			if (target.life <= 0 && target.GetGlobalNPC<ArmMarks>().Flared && C(p, 1)) E(p).Rally(0.2f, 20f);
			if (shot.kind != Attack.Burst || s.time > 0) return;
			s.time = 60;
			if (C(p, 4)) Cut(ref s.skill, 1.2f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, s.stance > 0 ? 10 : 0);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(10).AddIngredient(ItemID.SoulofFright, 10).AddIngredient(ItemID.ExplosivePowder, 20).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
