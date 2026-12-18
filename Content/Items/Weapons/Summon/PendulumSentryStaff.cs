using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Air sentry: a blade swings on a 120-px arm below it (hits enemies along its arc, every 15 ticks per enemy).</summary>
	public class PendulumSentryStaff : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(45, ModContent.ProjectileType<PendulumSentry>(), ItemRarityID.LightPurple, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PendulumSentry : ModProjectile
	{
		public override void SetStaticDefaults() => ProjectileID.Sets.MinionTargettingFeature[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.friendly = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		private Vector2 Blade => Projectile.Center + (MathHelper.PiOver2 + (float)Math.Sin(Main.GameUpdateCount * 0.07f + Projectile.whoAmI) * 1.2f).ToRotationVector2() * 120f;

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			if (Main.GameUpdateCount % 45 == 0) {
				SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.4f, Pitch = -0.4f }, Projectile.Center);
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center + (Blade - Projectile.Center) * 0.6f, Blade, 20f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			W5.DrawLine(Projectile.Center, Blade, new Color(200, 160, 80), 2f);
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, lightColor, 0f, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			Texture2D blade = TextureAssets.Projectile[ModContent.ProjectileType<CogShrapnel>()].Value;
			Main.EntitySpriteDraw(blade, Blade - Main.screenPosition, null, lightColor, Main.GameUpdateCount * 0.2f, blade.Size() / 2f, 2.2f, SpriteEffects.None, 0);
			return false;
		}
	}
}
