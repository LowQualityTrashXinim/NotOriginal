using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Shatterglass Wand crystal: double damage on a direct hit, bursts into 5 shards on walls.</summary>
	public class IceCrystalBolt : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.35f, 0.5f);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= 2f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Chilled>(), 180);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			SoundEngine.PlaySound(SoundID.Item27, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				Vector2 back = -oldVelocity.SafeNormalize(Vector2.UnitY) * 7f;
				for (int i = -2; i <= 2; i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, back.RotatedBy(i * 0.35f),
						ModContent.ProjectileType<FriendlyIceShard>(), (int)(Projectile.damage * 0.6f), 0f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}
}
