using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Chain Codex bolt: on hit, jumps to the nearest other enemy. ai[0] = jumps so far, ai[1] = enemy to skip.</summary>
	public class ChainBolt : ModProjectile
	{
		public const int MaxJumps = 4;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 2;
			Projectile.tileCollide = false;
		}

		public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[1] && Projectile.ai[0] > 0 ? false : null;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (Projectile.ai[0] >= MaxJumps) {
				Detonate(target);
				return;
			}
			NPC next = null;
			float best = 450f;
			foreach (NPC npc in Main.ActiveNPCs) {
				float d = Vector2.Distance(npc.Center, target.Center);
				if (npc.whoAmI != target.whoAmI && npc.CanBeChasedBy() && d < best) {
					best = d;
					next = npc;
				}
			}
			if (next == null) {
				Detonate(target);
			}
			if (next != null) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * 12f, Type,
					(int)(Projectile.damage * 0.85f), 0f, Projectile.owner, Projectile.ai[0] + 1, target.whoAmI);
			}
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 230, 255, 60), 0.6f, 0.08f);
			return false;
		}

		/// <summary>The last link of a chain bursts; the longer the chain, the bigger the burst.</summary>
		private void Detonate(NPC target) {
			float links = Projectile.ai[0] + 1;
			W5.Burst(Projectile.GetSource_FromThis(), target.Center, 50f + links * 15f, (int)(Projectile.damage * (0.5f + links * 0.4f)), 2f, Projectile.owner, W5Style.Electric, DamageClass.Magic);
		}
	}
}
