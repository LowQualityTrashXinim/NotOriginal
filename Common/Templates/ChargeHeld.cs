using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// Held while the use button is down; charges up to <see cref="MaxCharge"/> ticks and fires on release.
	/// The item spawns it with the ammo projectile type in ai[0] and its full shot damage as damage.
	/// The velocity holds the aim direction (owner client sets it, synced with netUpdate).
	/// </summary>
	public abstract class ChargeHeld : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		protected abstract int MaxCharge { get; }
		protected float Charge => Math.Min(1f, Projectile.localAI[0] / MaxCharge);
		protected abstract void Release(Player owner, Vector2 aim, float charge);
		protected virtual void ChargeEffects(Player owner, Vector2 aim, float charge) { }

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.hide = true;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool PreDraw(ref Color lightColor) => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead || owner.noItems || owner.CCed) {
				Projectile.Kill();
				return;
			}
			if (Projectile.owner == Main.myPlayer) {
				Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
				if (Vector2.Distance(aim, Projectile.velocity.SafeNormalize(Vector2.UnitX)) > 0.05f) {
					Projectile.velocity = aim;
					Projectile.netUpdate = true;
				}
			}
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Projectile.Center = owner.MountedCenter;
			owner.ChangeDir(dir.X > 0 ? 1 : -1);
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.itemRotation = MathF.Atan2(dir.Y * owner.direction, dir.X * owner.direction);

			if (owner.channel) {
				Projectile.timeLeft = 2;
				float before = Charge;
				Projectile.localAI[0]++;
				if (before < 1f && Charge >= 1f) {
					SoundEngine.PlaySound(SoundID.MaxMana, owner.Center);
				}
				ChargeEffects(owner, dir, Charge);
				return;
			}
			if (Projectile.owner == Main.myPlayer) {
				Release(owner, dir, Charge);
			}
			Projectile.Kill();
		}
	}
}
