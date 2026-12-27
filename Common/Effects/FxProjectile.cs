using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;
using NotOriginal.Content.Projectiles.Elements;

namespace NotOriginal.Common.Effects
{
	/// <summary>
	/// Gives every friendly projectile of the mod, and every vanilla one that a weapon, rune or accessory of the mod makes, a light of
	/// its own: a flash where it leaves, a trail, a hit and an end. Hostile projectiles are never touched.
	/// </summary>
	public class FxProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		/// <summary>The item it came from, or 0.</summary>
		int item;
		bool ours, ready, still, heavy;
		/// <summary>How long it has flown, for the rings that heavy shots leave behind.</summary>
		int flown;
		Color color;
		Motif motif;
		/// <summary>Where it was, newest first. Only for those that need it.</summary>
		Vector2[] past;

		/// <summary>Projectiles that already look like something of their own, or that have no body.</summary>
		static bool Own(Projectile p) => p.ModProjectile is ArmSwing or ArmWave or SwordSlash or W5Burst or W5Beam or HTelegraph;

		public override void OnSpawn(Projectile p, IEntitySource source) {
			if (Main.dedServ || p.hostile || p.trap || p.npcProj || p.owner < 0 || p.owner >= Main.maxPlayers) return;
			if (source is EntitySource_ItemUse use && use.Item != null) item = use.Item.type;
			else if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out FxProjectile f)) {
				item = f.item;
				ours = f.ours;
			}
			else if (Fx.Source > 0) item = Fx.Source;
			ours |= p.ModProjectile?.Mod == Mod || ItemLoader.GetItem(item)?.Mod == Mod;
			Player owner = Main.player[p.owner];
			if (Fx.Source != 0) Fx.Trigger(owner, Fx.Source);
			if (!ours || Fx.Strength <= 0f || p.owner != Main.myPlayer) return;
			if (source is EntitySource_ItemUse && Fx.Source == 0 && item == owner.HeldItem.type && !Own(p)) {
				heavy = owner.HeldItem.useTime >= 38 && p.velocity.LengthSquared() > 25f && !p.minion && !p.sentry && !ProjectileID.Sets.IsAWhip[p.type] && p.aiStyle != ProjAIStyleID.Spear;
				owner.GetModPlayer<FxPlayer>().Fired(p);
			}
		}

		/// <summary>Works out its look the first time it is needed: some set their element or style right after they appear.</summary>
		bool Ready(Projectile p) {
			if (!ours || p.hostile) return false;
			if (ready) return true;
			ready = true;
			if (p.TryGetGlobalProjectile(out ElementShot s) && s.kind != Attack.None && s.element != Element.None) {
				color = ElementInfo.ColorOf(s.element);
				motif = Palette.Of(s.element);
			}
			else if (p.ModProjectile is CardBolt or CardTornado or CardOrbiter) {
				W5Style style = (W5Style)(int)p.ai[0];
				color = W5.ColorOf(style);
				motif = Palette.Of(style);
			}
			else {
				if (!Palette.OfProjectile(p.type, out color)) color = item > 0 ? Palette.OfItem(item) : new Color(200, 220, 255);
				string name = p.ModProjectile?.Name ?? ProjectileID.Search.GetName(p.type);
				motif = Palette.MotifOf(name, color);
				if (motif == Motif.Spark && item > 0 && ItemLoader.GetItem(item) is { } from) motif = Palette.MotifOf(from.Name, color);
			}
			past = new Vector2[12];
			if (p.ModProjectile is ArmEntity) Fx.Arrive(p.Center, 34f, color, motif);
			return true;
		}

		static readonly List<Vector2> whip = new();

		/// <summary>The part that leaves a trail: the tip of a whip, the middle of everything else.</summary>
		static Vector2 Head(Projectile p) {
			if (!ProjectileID.Sets.IsAWhip[p.type]) return p.Center;
			whip.Clear();
			Projectile.FillWhipControlPoints(p, whip);
			return whip.Count > 0 ? whip[^1] : p.Center;
		}

		public override void PostAI(Projectile p) {
			if (Main.dedServ || !Ready(p) || Own(p) || Fx.Strength <= 0f) return;
			Vector2 at = Head(p);
			float moved = past[0] == Vector2.Zero ? 0f : at.Distance(past[0]);
			still = moved < 1.5f;
			Array.Copy(past, 0, past, 1, past.Length - 1);
			past[0] = at;
			int each = 7 * (p.extraUpdates + 1);
			if (heavy && moved > 4f && ++flown <= each * 3 && flown % each == 0 && Main.player[p.owner].heldProj != p.whoAmI) DustArt.Wake(at, p.velocity.SafeNormalize(Vector2.UnitX), flown / each - 1, color, motif);
			if (moved > 5f && Main.rand.NextBool(9 * (p.extraUpdates + 1)) && VisualConfig.Instance.Trails) Fx.Shed(at, p.velocity * 0.1f, color, motif);
		}

		public override bool PreDraw(Projectile p, ref Color lightColor) {
			if (!ready || p.hide || Own(p) || Fx.Strength <= 0f || !VisualConfig.Instance.Trails) return true;
			bool wh = ProjectileID.Sets.IsAWhip[p.type];
			// Held in hand: walking is no reason for a trail.
			if (!wh && p.aiStyle != ProjAIStyleID.Spear && Main.player[p.owner].heldProj == p.whoAmI) return true;
			float size = MathHelper.Clamp(Math.Min(p.width, p.height) * p.scale, 8f, 40f), seen = p.Opacity;
			// Fields and rings are large and slow: they have their own look.
			if (p.width > 110) return true;
			if (!wh) Fx.DrawGlow(Main.spriteBatch, p.Center, size * (still ? 1.1f : 1.5f), color, (still ? 0.28f : 0.5f) * seen);
			if (!still && past[1] != Vector2.Zero) {
				// Those with a trail of their own get a thinner one under it.
				bool has = ProjectileID.Sets.TrailCacheLength[p.type] > 1 && ProjectileID.Sets.TrailingMode[p.type] >= 0;
				Fx.DrawTrail(Head(p), past, wh ? 16f : size * 0.8f, color, (has ? 0.45f : 0.8f) * seen);
			}
			return true;
		}

		public override void OnHitNPC(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!Ready(p) || Fx.Strength <= 0f) return;
			if (p.ModProjectile is W5Burst b) {
				Fx.Impact(target.Center, (target.Center - p.Center).SafeNormalize(-Vector2.UnitY), W5.ColorOf(b.Look), Palette.Of(b.Look), hit.Crit, target);
				return;
			}
			Vector2 from = p.ModProjectile is ArmSwing or SwordSlash || ProjectileID.Sets.IsAWhip[p.type] ? Main.player[p.owner].Center : p.Center;
			Vector2 dir = p.velocity.LengthSquared() > 4f && from == p.Center ? p.velocity.SafeNormalize(Vector2.UnitX) : (target.Center - from).SafeNormalize(Vector2.UnitX);
			Color c = p.ModProjectile is ArmSwing or ArmWave && p.TryGetGlobalProjectile(out ElementShot s) ? ArmSwing.Tint(s) : color;
			Fx.Impact(target.Hitbox.ClosestPointInRect(from), dir, c, motif, hit.Crit, target, item);
		}

		public override void OnKill(Projectile p, int timeLeft) {
			if (ready && ours && !still && past[1] != Vector2.Zero && !Own(p) && !p.minion && !p.sentry && !ProjectileID.Sets.IsAWhip[p.type]) Fx.Fizzle(p.Center, color, motif);
		}
	}
}
