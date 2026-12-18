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
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class ClockworkSentryRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(52, ModContent.ProjectileType<ClockSentry>(), ItemRarityID.Pink, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Clockwork sentry: fires a brass bolt every 30 ticks; on every fourth beat, all your clock sentries fire a synchronized triple volley.</summary>
	public class ClockSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 36;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			NPC target = SentryTarget(650f);
			if (target != null && Main.GameUpdateCount % 30 == 0 && Projectile.owner == Main.myPlayer) {
				bool volley = Main.GameUpdateCount % 120 == 0;
				Vector2 dir = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX);
				for (int i = volley ? -1 : 0; i <= (volley ? 1 : 0); i++) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, dir.RotatedBy(i * 0.15f) * 12f, ModContent.ProjectileType<ClockBolt>(),
						volley ? (int)(Projectile.damage * 1.3f) : Projectile.damage, 1f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
				if (volley) {
					SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.6f, Volume = 0.5f }, Projectile.Center);
				}
			}
			Projectile.rotation = 0f;
		}
	}

	public class ClockBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 4;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
			Projectile.extraUpdates = 1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.12f);
			return false;
		}
	}
}
