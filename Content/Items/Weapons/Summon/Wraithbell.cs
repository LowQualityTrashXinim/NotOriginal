using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Dropped by Bell Wraiths. A floating bell that tolls when enemies come close.</summary>
	public class Wraithbell : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(26, ModContent.ProjectileType<WraithbellSentry>(), ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 50));
	}

	/// <summary>Wraithbell: tolls when enemies come close. Each toll adds a knell to enemies in range; the third knell dooms them for a heavy hit.</summary>
	public class WraithbellSentry : W6AirSentry
	{
		protected override int Rate => 60;
		protected override float Range => 260f;

		protected override void Fire(NPC target) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<KnellRing>(),
				Projectile.damage, 3f, Projectile.owner, 240f);
			p.DamageType = DamageClass.Summon;
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f }, Projectile.Center);
		}
	}

	/// <summary>A tolling ring. Every enemy it hits gains a knell; at three knells, the enemy takes a heavy doom hit.</summary>
	public class KnellRing : HymnRing
	{
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (r.knellTime <= 0) {
				r.knells = 0;
			}
			r.knells++;
			r.knellTime = 300;
			if (r.knells >= 3) {
				r.knells = 0;
				Main.player[Projectile.owner].ApplyDamageToNPC(target, Projectile.damage * 4, 0f, 0, false, DamageClass.Summon);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(target.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(6f, 6f), 100, default, 1.4f).noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.Item119, target.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float radius = Projectile.ai[0] * (1f - Projectile.timeLeft / 24f) + 10f;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(170, 255, 235, 0) * Projectile.Opacity, 0f, tex.Size() / 2f, radius * 2f / tex.Width,
				SpriteEffects.None, 0);
			return false;
		}
	}
}
