using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Projectiles
{
	/// <summary>Watcher's Eye: orbits you, firing at the enemy nearest the cursor while you aren't attacking.</summary>
	public class WatcherEye : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.netImportant = true;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active || !owner.GetModPlayer<Wave5Player>().watcherEye) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			Projectile.ai[0]++;
			Vector2 goal = owner.Center + (Projectile.ai[0] * 0.04f).ToRotationVector2() * new Vector2(50f, 24f) - new Vector2(0, 30f);
			Projectile.Center = Vector2.Lerp(Projectile.Center, goal, 0.25f);
			Lighting.AddLight(Projectile.Center, 0.4f, 0.4f, 0.2f);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			NPC target = null;
			float best = 220f;
			foreach (NPC npc in Main.ActiveNPCs) {
				float d = Vector2.Distance(npc.Center, Main.MouseWorld);
				if (npc.CanBeChasedBy() && d < best && Vector2.Distance(npc.Center, owner.Center) < 700f) {
					best = d;
					target = npc;
				}
			}
			Projectile.rotation = target != null ? (target.Center - Projectile.Center).ToRotation() : 0f;
			if (target != null && owner.itemAnimation == 0 && Projectile.ai[0] % 30 == 0) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f,
					ModContent.ProjectileType<WatcherBolt>(), Projectile.damage, 1f, Projectile.owner);
			}
		}
	}
}
