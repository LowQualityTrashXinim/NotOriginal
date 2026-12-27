using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Elements
{
	/// <summary>
	/// Something a skill or burst leaves in the world. It keeps the damage and element it was made with
	/// (<see cref="ElementShot"/>), so it goes on working after you switch weapons. Override Step.
	/// </summary>
	public abstract class ArmEntity : ModProjectile
	{
		/// <summary>Ticks it lasts.</summary>
		protected abstract int Life { get; }
		/// <summary>Whether touching it hurts (every 20 ticks).</summary>
		protected virtual bool Contact => false;
		protected virtual int Size => 32;
		protected virtual bool Bob => true;

		protected ElementShot Tag => Projectile.GetGlobalProjectile<ElementShot>();
		protected Player Owner => Main.player[Projectile.owner];

		public override void SetDefaults() {
			Projectile.width = Projectile.height = Size;
			Projectile.friendly = Contact;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.timeLeft = Life;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool? CanDamage() => Contact ? null : false;

		/// <summary>Every tick, counted from 1.</summary>
		protected abstract void Step(Player p, int t);

		public sealed override void AI() {
			Player p = Owner;
			if (!p.active || p.dead) {
				Projectile.Kill();
				return;
			}
			Lighting.AddLight(Projectile.Center, ElementInfo.ColorOf(Tag.element).ToVector3() * 0.6f);
			Step(p, (int)++Projectile.localAI[0]);
		}

		/// <summary>You hit an enemy with any elemental weapon (reactions don't count).</summary>
		public virtual void Struck(NPC n, ElementShot s) { }
		/// <summary>Your bonuses while it's out, every tick with the rest of your equipment.</summary>
		public virtual void Support(Player p, ElementPlayer e) { }
		/// <summary>You landed from a plunge.</summary>
		public virtual void Landed(Player p) { }
		protected bool Inside(Player p, float tiles) => p.Distance(Projectile.Center) < tiles * 16f;
		protected bool Star(int n) => Owner.GetModPlayer<ElementPlayer>().Star(Tag.arm, n);

		protected bool Mine => Projectile.owner == Main.myPlayer;
		protected void Blast(float tiles, float mult, float knockback = 3f, bool strong = true) => BlastAt(Projectile.Center, tiles, mult, knockback, strong);
		protected void BlastAt(Vector2 at, float tiles, float mult, float knockback = 3f, bool strong = true) {
			if (Mine) Arms.Blast(Projectile, at, tiles, mult, knockback, strong);
		}

		protected static List<NPC> Near(Vector2 at, float tiles) => SpellGearPlayer.Near(at, tiles);

		/// <summary>Something this one leaves behind, with the same element, power and weapon.</summary>
		protected T Spawn<T>(Vector2 at, Vector2 velocity) where T : ArmEntity {
			Projectile s = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(), 0, 0f, Projectile.owner);
			s.DamageType = Projectile.DamageType;
			s.GetGlobalProjectile<ElementShot>().Copy(Tag);
			return (T)s.ModProjectile;
		}

		protected ElementPlayer Holder => Owner.GetModPlayer<ElementPlayer>();
		protected ArmState Arm => Holder.State(Tag.arm);

		protected static void Weaken(NPC n, Element e, int ticks) {
			ElementNPC k = ElementNPC.Of(n);
			k.weak = e;
			k.weakTime = Math.Max(k.weakTime, ticks);
		}

		/// <summary>Follows its owner at an offset, mirrored to the side you face away from.</summary>
		protected void Follow(Player p, float x, float y, float pull = 0.12f) {
			Projectile.Center = Vector2.Lerp(Projectile.Center, p.Center + new Vector2(-p.direction * x, y), pull);
			Projectile.spriteDirection = p.direction;
		}

		/// <summary>A ring of dust that shows how far it reaches.</summary>
		protected void Edge(float tiles, int count = 3) {
			for (int i = 0; i < count; i++) Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2CircularEdge(tiles * 16f, tiles * 16f), W5.DustOf(ElementInfo.StyleOf(Tag.element)), Vector2.Zero, 120, default, 0.9f).noGravity = true;
		}

		/// <summary>The first element found on enemies nearby: wind weapons take it on.</summary>
		protected Element Absorb(float tiles) {
			foreach (NPC n in Near(Projectile.Center, tiles)) {
				Element e = ElementNPC.Of(n).aura;
				if (e != Element.None) return e;
			}
			return Element.None;
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float bob = Bob ? (float)Math.Sin(Main.GameUpdateCount * 0.07f) * 3f : 0f;
			float fade = Math.Min(1f, Projectile.timeLeft / 20f);
			Vector2 at = Projectile.Center + new Vector2(0f, bob) - Main.screenPosition;
			SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			Color glow = ElementInfo.ColorOf(Tag.element);
			glow.A = 0;
			for (int i = 0; i < 4; i++) Main.EntitySpriteDraw(tex, at + (MathHelper.PiOver2 * i).ToRotationVector2() * 2f, null, glow * 0.4f * fade, Projectile.rotation, tex.Size() / 2f, Projectile.scale, flip);
			Main.EntitySpriteDraw(tex, at, null, Color.Lerp(lightColor, Color.White, 0.6f) * fade, Projectile.rotation, tex.Size() / 2f, Projectile.scale, flip);
			return false;
		}
	}
}
