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
	/// Base for projectiles that stick into an NPC. ai[0] = stuck NPC index + 1 (0 while flying).
	/// While stuck it follows the NPC at the offset where it hit and stops dealing contact damage.
	/// </summary>
	public abstract class StickingProjectile : ModProjectile
	{
		protected int StuckTo => (int)Projectile.ai[0] - 1;
		protected bool Stuck => Projectile.ai[0] > 0;
		protected virtual int StuckTime => 600;

		public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.WriteVector2(offset);
		public override void ReceiveExtraAI(System.IO.BinaryReader reader) => offset = reader.ReadVector2();

		protected Vector2 offset;

		public override void AI() {
			if (Stuck) {
				NPC npc = Main.npc[StuckTo];
				if (!npc.active || npc.dontTakeDamage) {
					Projectile.Kill();
					return;
				}
				Projectile.Center = npc.Center + offset;
				Projectile.velocity = Vector2.Zero;
				Projectile.gfxOffY = npc.gfxOffY;
				StuckAI(npc);
				return;
			}
			FlyAI();
		}

		protected virtual void FlyAI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		protected virtual void StuckAI(NPC npc) { }

		public override bool? CanDamage() => Stuck ? false : null;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Stuck || !target.active || target.life <= 0) {
				return;
			}
			Projectile.ai[0] = target.whoAmI + 1;
			offset = (Projectile.Center - target.Center) * 0.7f;
			Projectile.timeLeft = StuckTime;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.netUpdate = true;
		}

		/// <summary>Number of this owner's projectiles of type <paramref name="type"/> stuck in <paramref name="npc"/>.</summary>
		public static int CountIn(NPC npc, int type, int owner) {
			int n = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == owner && (int)p.ai[0] - 1 == npc.whoAmI) {
					n++;
				}
			}
			return n;
		}
	}
}
