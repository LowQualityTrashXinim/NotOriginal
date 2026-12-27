using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Effects;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>
	/// Invisible circular burst. ai[0] = radius, ai[1] = <see cref="W5Style"/>, ai[2] = excluded NPC + 1.
	/// Hits each enemy inside once. The spawner sets DamageType.
	/// </summary>
	public class W5Burst : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		private W5Style Style => (W5Style)(int)Projectile.ai[1];
		public W5Style Look => Style;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 4;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			if (Projectile.localAI[0] == 0f) {
				Projectile.localAI[0] = 1f;
				float r = Projectile.ai[0];
				Fx.Burst(Projectile.Center, r, W5.ColorOf(Style), Palette.Of(Style));
				int dust = W5.DustOf(Style);
				int count = (int)MathHelper.Clamp(r / 4f, 8, 48);
				for (int i = 0; i < count; i++) {
					Vector2 dir = (MathHelper.TwoPi * i / count).ToRotationVector2();
					Dust d = Dust.NewDustPerfect(Projectile.Center + dir * r * 0.3f, dust, dir * r / 14f, 100, default, 1.4f);
					d.noGravity = true;
				}
				SoundStyle sound = Style switch {
					W5Style.Ice => SoundID.Item27,
					W5Style.Music => SoundID.Item26,
					W5Style.Electric => SoundID.Item94,
					W5Style.Water => SoundID.Item86,
					W5Style.Steel => SoundID.Item37,
					W5Style.Bone => SoundID.NPCHit2,
					_ => SoundID.Item14,
				};
				SoundEngine.PlaySound(sound with { Volume = 0.5f }, Projectile.Center);
			}
			Lighting.AddLight(Projectile.Center, W5.ColorOf(Style).ToVector3() * 0.6f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(Projectile.Center, Projectile.ai[0], targetHitbox);

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[2] - 1 ? false : null;

		/// <summary>
		/// Push enemies away from the burst's centre. The burst doesn't move, so without this Terraria knocks everything to the
		/// right, which could throw enemies into the player. An enemy right at the centre is pushed away from the owner.
		/// </summary>
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			float dx = target.Center.X - Projectile.Center.X;
			if (Math.Abs(dx) < 8f) {
				dx = target.Center.X - Main.player[Projectile.owner].Center.X;
			}
			modifiers.HitDirectionOverride = dx >= 0f ? 1 : -1;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, Style);

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
