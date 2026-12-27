using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles.Elements
{
	public enum SwingMode { Down, Up, Thrust, Spin, Plunge }

	/// <summary>
	/// A held melee attack of an elemental weapon, drawn with the weapon's own sprite (which points up-right).
	/// ai[0] = <see cref="SwingMode"/>, ai[1] = duration, ai[2] = scale. Its texture is the slash behind the blade.
	/// </summary>
	public class ArmSwing : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.ownerHitCheck = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
			Projectile.timeLeft = 2;
		}

		/// <summary>Enemies this cut has hit, shared with the slash it sends out.</summary>
		readonly bool[] struck = new bool[Main.maxNPCs];
		bool sent;

		static readonly Dictionary<int, Color> tints = new();

		/// <summary>The color of a slash: its element's, or without one the color of the blade itself.</summary>
		public static Color Tint(ElementShot shot) {
			if (shot.element != Element.None || Main.dedServ) return ElementInfo.ColorOf(shot.element);
			if (tints.TryGetValue(shot.arm, out Color known)) return known;
			if (ItemLoader.GetItem(shot.arm) is not ElementalArm arm) return Color.White;
			Texture2D tex = arm.SwingSprite;
			Color[] data = new Color[tex.Width * tex.Height];
			tex.GetData(data);
			Vector3 sum = Vector3.Zero;
			// The upper right half is the blade. Bright and colorful pixels count more than outlines and shading.
			for (int y = 0; y < tex.Height; y++) for (int x = 0; x < tex.Width; x++) {
				Color c = data[y * tex.Width + x];
				if (c.A < 200 || x - y < 0) continue;
				int max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
				sum += c.ToVector3() * (max / 255f) * (0.2f + (max - min) / 255f);
			}
			float top = Math.Max(sum.X, Math.Max(sum.Y, sum.Z));
			return tints[shot.arm] = top <= 0f ? Color.White : new Color(sum / top);
		}

		public override void Unload() => tints.Clear();

		SwingMode Mode => (SwingMode)(int)Projectile.ai[0];
		float Progress => Projectile.localAI[0] / Math.Max(1f, Projectile.ai[1]);
		int Arm => Projectile.GetGlobalProjectile<ElementShot>().arm;
		Grip Grip => (ItemLoader.GetItem(Arm) as ElementalArm)?.Grip ?? Grip.Sword;
		Texture2D Sprite => (ItemLoader.GetItem(Arm) as ElementalArm)?.SwingSprite ?? TextureAssets.Item[ItemID.IronShortsword].Value;
		/// <summary>From the butt of the sprite to the hand.</summary>
		float Hold => Grip switch { Grip.Spear => 30f, Grip.Greatsword => 14f, Grip.Fists => 4f, _ => 9f };
		float Reach => (Sprite.Size().Length() - Hold - 4f) * Projectile.ai[2];

		float AngleAt(float t) {
			float aim = Projectile.velocity.ToRotation();
			float ease = MathHelper.SmoothStep(0f, 1f, Terraria.Utils.Clamp(t, 0f, 1f));
			float wide = Grip == Grip.Greatsword ? 2.2f : 1.8f;
			return Mode switch {
				SwingMode.Down => aim + MathHelper.Lerp(-wide, wide, ease) * Projectile.direction,
				SwingMode.Up => aim + MathHelper.Lerp(wide, -wide, ease) * Projectile.direction,
				SwingMode.Spin => aim + (ease * MathHelper.TwoPi * 1.25f - 1.6f) * Projectile.direction,
				SwingMode.Plunge => MathHelper.PiOver2 - 0.3f * Projectile.direction,
				_ => aim,
			};
		}

		float Push => Mode == SwingMode.Thrust ? -10f + 30f * (float)Math.Sin(Math.Min(1f, Progress * 1.2f) * MathHelper.Pi) : 2f;
		Vector2 Hand(Player p, float angle) => p.MountedCenter + new Vector2(0f, 2f) + angle.ToRotationVector2() * (6f + Push);

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (!p.active || p.dead) {
				Projectile.Kill();
				return;
			}
			if (Projectile.localAI[0] == 0f) Projectile.direction = Mode == SwingMode.Plunge ? p.direction : Projectile.velocity.X >= 0f ? 1 : -1;
			Projectile.localAI[0]++;
			bool alive = Mode == SwingMode.Plunge ? p.GetModPlayer<ElementPlayer>().plunging : Projectile.localAI[0] < Projectile.ai[1];
			if (alive) Projectile.timeLeft = 2;
			float angle = AngleAt(Progress);
			p.heldProj = Projectile.whoAmI;
			if (Mode != SwingMode.Plunge) p.ChangeDir(Projectile.direction);
			p.itemTime = p.itemAnimation = Math.Max(p.itemAnimation, 2);
			p.itemRotation = (float)Math.Atan2(Math.Sin(angle) * p.direction, Math.Cos(angle) * p.direction);
			p.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, angle - MathHelper.PiOver2);
			Projectile.Center = Hand(p, angle) + angle.ToRotationVector2() * Reach * 0.5f;
			if (!sent && Progress >= 0.35f) Send(p);
			Element e = Projectile.GetGlobalProjectile<ElementShot>().element;
			if (e != Element.None && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Hand(p, angle) + angle.ToRotationVector2() * Reach * Main.rand.NextFloat(0.5f, 1f), W5.DustOf(ElementInfo.StyleOf(e)), Vector2.Zero, 0, default, 1.1f).noGravity = true;
				Lighting.AddLight(Projectile.Center, ElementInfo.ColorOf(e).ToVector3() * 0.5f);
			}
		}

		/// <summary>Normal and charged cuts of swords and greatswords send a slash toward the cursor, when the blade passes it.</summary>
		void Send(Player p) {
			sent = true;
			ElementShot shot = Projectile.GetGlobalProjectile<ElementShot>();
			if (Projectile.owner != Main.myPlayer || Mode is SwingMode.Spin or SwingMode.Plunge || shot.kind == Attack.Skill) return;
			if (ItemLoader.GetItem(Arm) is not ElementalArm { SlashTiles: > 0f } arm) return;
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			float start = Reach * 0.4f, speed = arm.Heavy ? 14f : 17f;
			Projectile w = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), p.MountedCenter + dir * start, dir * speed, ModContent.ProjectileType<ArmWave>(), Math.Max(1, (int)(Projectile.damage * ArmWave.Share)), Projectile.knockBack * 0.7f, Projectile.owner);
			w.DamageType = Projectile.DamageType;
			w.scale = Math.Min(1.8f, Reach / 90f) * (Mode == SwingMode.Thrust ? 0.7f : 1f);
			w.timeLeft = (int)((arm.SlashTiles * 16f - start) / speed);
			ArmWave wave = (ArmWave)w.ModProjectile;
			wave.struck = struck;
			wave.near = Reach;
		}

		public override bool? CanHitNPC(NPC target) => struck[target.whoAmI] ? false : null;
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => struck[target.whoAmI] = true;

		public override bool ShouldUpdatePosition() => false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Player p = Main.player[Projectile.owner];
			float _ = 0f;
			// Also the angle halfway back, so a fast swing doesn't skip over small enemies.
			foreach (float t in new[] { Progress, Progress - 0.5f / Math.Max(1f, Projectile.ai[1]) }) {
				Vector2 dir = AngleAt(t).ToRotationVector2(), hand = Hand(p, AngleAt(t));
				if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), hand - dir * 8f, hand + dir * Reach, (Grip == Grip.Greatsword ? 26f : 18f) * Math.Max(1f, Projectile.ai[2]), ref _)) return true;
			}
			return false;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X > Main.player[Projectile.owner].Center.X ? 1 : -1;

		public override bool PreDraw(ref Color lightColor) {
			Player p = Main.player[Projectile.owner];
			Element e = Projectile.GetGlobalProjectile<ElementShot>().element;
			bool turning = Mode is SwingMode.Down or SwingMode.Up or SwingMode.Spin;
			float angle = AngleAt(Progress);
			if (turning) {
				Texture2D slash = TextureAssets.Projectile[Type].Value;
				Color c = Tint(Projectile.GetGlobalProjectile<ElementShot>()) * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, Progress)) * (e == Element.None ? 0.55f : 0.75f);
				c.A = 0;
				// The slash's bright end is at angle 0 and its tail runs counter-clockwise, so upward swings flip it.
				bool back = Projectile.direction * (Mode == SwingMode.Up ? -1 : 1) < 0;
				Main.EntitySpriteDraw(slash, p.MountedCenter - Main.screenPosition, null, c, angle, slash.Size() / 2f, (Reach + 8f) / 58f, back ? SpriteEffects.FlipVertically : SpriteEffects.None);
			}
			Texture2D tex = Sprite;
			bool left = Projectile.direction < 0;
			float inset = Hold * 0.7071f;
			Vector2 origin = left ? new Vector2(tex.Width - inset, tex.Height - inset) : new Vector2(inset, tex.Height - inset);
			float rotation = angle + (left ? MathHelper.PiOver4 * 3f : MathHelper.PiOver4);
			Main.EntitySpriteDraw(tex, Hand(p, angle) - Main.screenPosition, null, lightColor, rotation, origin, Projectile.ai[2], left ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
			return false;
		}
	}
}
