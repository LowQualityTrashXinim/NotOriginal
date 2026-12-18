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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CompassRoseStaff : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(140, ModContent.ProjectileType<CompassSentry>(), ItemRarityID.Red, Item.sellPrice(gold: 15));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Compass sentry: fires four needles of light that swing round to converge on its target.</summary>
	public class CompassSentry : W6AirSentry
	{
		protected override int Rate => 80;

		protected override void Fire(NPC target) {
			float toTarget = (target.Center - Projectile.Center).ToRotation();
			for (int i = 0; i < 4; i++) {
				float start = toTarget + MathHelper.PiOver4 + MathHelper.PiOver2 * i;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CompassNeedle>(),
					Projectile.damage, 1f, Projectile.owner, start, toTarget, Projectile.whoAmI);
				p.DamageType = DamageClass.Summon;
			}
		}
	}

	/// <summary>A needle of light from its sentry (ai[2]) that turns from ai[0] to ai[1] over its life, hitting what it sweeps.</summary>
	public class CompassNeedle : ModProjectile
	{
		public const float Length = 480f;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		private float Angle {
			get {
				float t = MathHelper.SmoothStep(0f, 1f, Math.Min(1f, (30 - Projectile.timeLeft) / 22f));
				return Utils.AngleLerp(Projectile.ai[0], Projectile.ai[1], t);
			}
		}

		public override void AI() {
			Projectile sentry = Main.projectile[(int)Projectile.ai[2]];
			if (sentry.active) {
				Projectile.Center = sentry.Center;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 8f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float _ = 0f;
			Vector2 end = Projectile.Center + Angle.ToRotationVector2() * Length;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, end, 10f, ref _);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 scale = new(Length / tex.Width, 1f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(190, 225, 255, 0) * Projectile.Opacity, Angle, new Vector2(0, tex.Height / 2f),
				scale, SpriteEffects.None, 0);
			return false;
		}
	}
}
