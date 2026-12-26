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
	/// <summary>Stone greatsword that is also a parasol, and also a shotgun.</summary>
	public class RosethornParasol : ElementalArm
	{
		public override Element Element => Element.Stone;
		public override Grip Grip => Grip.Greatsword;
		protected override int Damage => 125;
		protected override int Speed => 32;
		protected override int Rarity => ItemRarityID.Yellow;
		protected override float SkillCooldown => 9f;
		protected override float BurstCooldown => 15f;
		public override int Combo => 4;
		protected override int ChargedMana => 12;
		protected override float ChargedTime => 1.4f;

		protected override Element Infusion(Player p, ArmState s) => s.stance > 0 ? Element : Element.None;

		public override int Charges => 2;

		protected override void Charged(Player p, ArmState s, Vector2 aim) => Swing(p, aim, SwingMode.Spin, 1.3f, Attack.Charged, 36);

		public override void OnShard(Player p, ArmState s) => s.stacks = Math.Min(6, s.stacks + 1);

		protected override void Skill(Player p, ArmState s, Vector2 aim, bool down) {
			Spend(p, s);
			if (down) {
				foreach (Projectile o in Main.ActiveProjectiles) {
					if (o.owner != p.whoAmI || o.ModProjectile is not ElementShard) continue;
					o.Center = p.Center;
					o.localAI[0] = 30f;
					OnShard(p, s);
				}
			}
			int shells = s.stacks, spikes = 5 + 2 * Math.Min(3, shells), beyond = Math.Max(0, shells - 3);
			s.stacks = C(p, 6) ? beyond : 0;
			int crit = C(p, 2) ? 10 * Math.Min(3, shells) : 0;
			s.count[6] = beyond;
			s.clock[6] = 40;
			for (int i = 0; i < spikes; i++) {
				ArmBolt b = Bolt(p, p.MountedCenter + aim * 34f, aim.RotatedByRandom(0.22f) * Main.rand.NextFloat(15f, 19f), 0.6f * (1f + 0.15f * beyond), Attack.Skill, Element, Look.Spike, Fly.Straight, pierce: 2, strong: i == 0);
				b.Projectile.CritChance += crit;
				b.Projectile.timeLeft = 34;
			}
			if (C(p, 1)) Cut(ref s.burst, Math.Min(3, shells));
			s.count[2] = C(p, 2) ? 1 : 0;
			s.clock[2] = 60;
			s.stance = 240;
			p.velocity -= aim * 5f;
			Sound(SoundID.Item36, p.Center);
		}

		protected override void Burst(Player p, ArmState s, Vector2 aim) {
			Vector2 at = Cursor(p, 40f);
			for (int i = 0; i < 3; i++) Later(p, 4 + i * 7, () => Blast(p, at + Main.rand.NextVector2Circular(40f, 30f), 6f, 0.55f, Attack.Burst, Element, 4f));
			Summon<CannonSalute>(p, p.Center - Vector2.UnitY * 110f, Vector2.Zero, 0f, Attack.Burst);
		}

		public override void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) {
			ArmState s = S(p);
			if (s.stance > 0 && shot.kind is Attack.Normal or Attack.Charged or Attack.Plunge) m.SourceDamage += 0.4f;
			if (shot.kind == Attack.Skill && C(p, 6)) m.CritDamage += 0.35f * s.count[6];
		}

		public override void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) {
			ArmState s = S(p);
			if (shot.kind != Attack.Skill || s.count[2] == 0) return;
			s.count[2] = 0;
			Arms.Blast(p, target.Center, 4.5f, shot, 0.95f, Element, Attack.Burst, 4f);
		}

		public override (int, int) Gauge(Player p, ArmState s) => (s.stacks, 6);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(8).AddIngredient(ItemID.LunarTabletFragment, 8).AddIngredient(ItemID.IllegalGunParts).AddIngredient(ItemID.Umbrella).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
