using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>
	/// The seed a Bloom drops. Bursts after 6 seconds. A Lightning hit within 6 tiles turns it into a homing shot (Hyperbloom), a
	/// Fire hit into a bigger blast (Burgeon). At most 5 at once: a sixth makes the oldest burst.
	/// </summary>
	public class SeedCore : ArmEntity
	{
		protected override int Life => 360;
		protected override int Size => 20;
		/// <summary>Growth from Mastery when it was made.</summary>
		float grow = 1f;
		bool spent;
		/// <summary>Taken by a weapon instead of bursting.</summary>
		public void Take() {
			spent = true;
			Projectile.Kill();
		}
		/// <summary>Ripened by Lotus Dancer: too quick to react with, but bigger.</summary>
		bool ripe;

		public static void Drop(Player p, Vector2 at, ElementShot from, float grow) {
			int type = ModContent.ProjectileType<SeedCore>();
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.type != type || o.owner != p.whoAmI) continue;
				count++;
				if (oldest == null || o.timeLeft < oldest.timeLeft) oldest = o;
			}
			if (count >= 5) oldest.Kill();
			Projectile s = Projectile.NewProjectileDirect(p.GetSource_Misc("Element"), at, new Vector2(Main.rand.NextFloat(-2.5f, 2.5f), -3f), type, 0, 0f, p.whoAmI);
			s.GetGlobalProjectile<ElementShot>().Set(Element.Grass, Attack.Reaction, from.power, from.arm, applies: false);
			((SeedCore)s.ModProjectile).grow = grow;
			if (p.GetModPlayer<ElementPlayer>().bounty > 0) {
				((SeedCore)s.ModProjectile).ripe = true;
				s.timeLeft = 25;
			}
		}

		public static void Trigger(Player p, Vector2 at, ElementShot by) {
			int type = ModContent.ProjectileType<SeedCore>();
			foreach (Projectile o in Main.ActiveProjectiles) {
				if (o.type == type && o.owner == p.whoAmI && o.Distance(at) < 96f && o.ModProjectile is SeedCore { spent: false } core && core.Projectile.localAI[0] > 5) core.React(p, by);
			}
		}

		void React(Player p, ElementShot by) {
			spent = true;
			ElementPlayer e = p.GetModPlayer<ElementPlayer>();
			Reaction r = by.element == Element.Lightning ? Reaction.Hyperbloom : Reaction.Burgeon;
			float mult = 1f + ElementInfo.Transform(e.mastery) + e.reaction[(int)r];
			CombatText.NewText(Projectile.Hitbox, ElementInfo.ColorOf(r), ElementInfo.Name(r));
			if (r == Reaction.Burgeon) Arms.Blast(p, Projectile.Center, 6f, by.power, by.arm, 1.8f * mult, Element.Grass, Attack.Reaction, 4f, applies: false);
			else {
				Projectile s = Projectile.NewProjectileDirect(p.GetSource_Misc("Element"), Projectile.Center, new Vector2(0f, -9f), ModContent.ProjectileType<ArmBolt>(), Math.Max(1, (int)(by.power * 1.8f * mult)), 1f, p.whoAmI, (int)Look.Leaf, (int)Fly.Homing);
				s.tileCollide = false;
				s.GetGlobalProjectile<ElementShot>().Set(Element.Grass, Attack.Reaction, by.power, by.arm, applies: false);
			}
			NPC near = Near(Projectile.Center, 12f) is { Count: > 0 } list ? list[0] : null;
			if (near != null) e.Reacted(r, Element.Grass, near, by);
			Projectile.Kill();
		}

		protected override void Step(Player p, int t) {
			Projectile.velocity *= 0.93f;
			Projectile.scale = 1f + 0.08f * (float)Math.Sin(t * 0.15f) + (Projectile.timeLeft < 40 ? 0.01f * (40 - Projectile.timeLeft) : 0f);
			if (Main.rand.NextBool(8)) Dust.NewDustPerfect(Projectile.Center, DustID.JungleGrass, Main.rand.NextVector2Circular(1.5f, 1.5f)).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			if (!spent && Mine) Arms.Blast(Owner, Projectile.Center, ripe ? 7f : 5f, Tag, (ripe ? 1.8f : 1.2f) * grow, Element.Grass, Attack.Reaction, 3f, applies: false);
		}
	}
}
