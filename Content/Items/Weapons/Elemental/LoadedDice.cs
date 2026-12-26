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
	/// <summary>Water bow of a gambler who always wins: threads, dice, and one shot that was never fair.</summary>
	public class LoadedDice : ElementalArm
	{
		public override Element Element => Element.Water;
		public override Grip Grip => Grip.Bow;
		protected override int Damage => 67;
		protected override int Speed => 18;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 10f;
		protected override float BurstCooldown => 18f;
		public override int Combo => 4;
		protected override int ChargedMana => 10;
		protected override float ChargedTime => 2.0f;

		protected override bool SkillReady(Player p, ArmState s) => s.stance > 0 || s.skill <= 0 || C(p, 1) && s.clock[1] <= 0;

		bool Ready(ArmState s) => s.stacks > 0 || s.time <= 0;
		protected override float ChargedPace(Player p, ArmState s) => Ready(s) ? 0.8f : ChargedTime;

		protected override void Normal(Player p, ArmState s, Vector2 aim, int step) {
			s.time = 300;
			if (s.count[6] > 0) {
				s.count[6]--;
				Barb(p, aim, 1.5f);
			}
			else Bolt(p, p.MountedCenter + aim * 20f, aim * 14f, step == 3 ? 1.3f : 1f, Attack.Normal, Element.None, Look.Arrow, Fly.Arrow);
		}

		void Barb(Player p, Vector2 aim, float more) => Bolt(p, p.MountedCenter + aim * 20f, aim * 21f, 0.4f, Attack.Charged, Element, Look.Icicle, Fly.Straight, 5f, 2.8f * more, strong: true);

		protected override void Charged(Player p, ArmState s, Vector2 aim) {
			bool ready = Ready(s);
			s.stacks = 0;
			s.time = 300;
			if (ready) Barb(p, aim, 1f);
			else Bolt(p, p.MountedCenter + aim * 20f, aim * 18f, 1.8f, Attack.Charged, Element, Look.Arrow, Fly.Straight, strong: true);
		}

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			if (s.stance > 0) {
				s.stance = 0;
				StanceEnd(p, s);
				return;
			}
			if (s.skill <= 0) s.skill = Cool(p, SkillCooldown);
			else s.clock[1] = Cool(p, SkillCooldown);
			s.stance = 180;
			p.ChangeDir(aim.X >= 0f ? 1 : -1);
			Sound(SoundID.Item24, p.Center);
		}

		public override void HoldArm(Player p, ArmState s) {
			if (s.stance > 0) {
				int dir = p.controlLeft ? -1 : p.controlRight ? 1 : p.direction;
				p.velocity.X = dir * 13f;
				p.fallStart = (int)(p.position.Y / 16f);
				Dust.NewDustPerfect(p.Center, DustID.DungeonWater, Vector2.Zero, 0, default, 1.5f).noGravity = true;
				foreach (NPC n in Near(p.Center, 5f)) n.AddBuff(ModContent.BuffType<LifelineMark>(), 240);
			}
			if (s.count[4] > 0) E(p).element[(int)Element] += 0.1f * s.count[4];
		}

		public override void StanceEnd(Player p, ArmState s) {
			int mark = ModContent.BuffType<LifelineMark>(), count = 0;
			DiceThrow dice = Find<DiceThrow>(p);
			foreach (NPC n in Near(p.Center, 80f)) {
				int at = n.FindBuffIndex(mark);
				if (at < 0) continue;
				n.DelBuff(at);
				if (++count > 8) continue;
				Blast(p, n.Center, 3f, 2.3f, Attack.Skill, Element, 4f);
				if (Main.rand.NextFloat() < 0.34f) s.stacks = 1;
				dice?.Throw(n, 1);
			}
			if (count == 0 || !C(p, 4)) return;
			s.count[4] = Math.Min(4, count);
			s.clock[4] = 1500;
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Blast(p, p.Center, 7f, 1.8f, Attack.Burst, Element, 4f);
			Summon<DiceThrow>(p, p.Center, Vector2.Zero, 0f, Attack.Burst);
			if (!C(p, 6)) return;
			s.count[6] = 5;
			s.clock[6] = 1200;
		}

		public override (int, int) Gauge(Player p, ArmState s) => (Ready(s) ? 1 : 0, 1);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(10).AddIngredient(ItemID.ChlorophyteBar, 10).AddIngredient(ItemID.WhiteString).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
