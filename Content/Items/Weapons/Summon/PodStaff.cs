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
	public class PodStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(62, ModContent.ProjectileType<PodSentry>(), ItemRarityID.Lime, Item.sellPrice(gold: 7));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Pod sentry: stockpiles seed pods while nothing is near (up to six), then fires the whole stock as a salvo at the first enemy.</summary>
	public class PodSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 32;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			NPC target = SentryTarget(600f);
			if (target == null) {
				if (Projectile.ai[0] >= 40 && Projectile.ai[1] < 6) {
					Projectile.ai[0] = 0;
					Projectile.ai[1]++;
				}
				return;
			}
			if (Projectile.ai[0] < 30 || Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile.ai[0] = 0;
			int shots = 1 + (int)Projectile.ai[1];
			Projectile.ai[1] = 0;
			Projectile.netUpdate = true;
			Vector2 dir = (target.Center - Projectile.Top).SafeNormalize(Vector2.UnitX);
			for (int i = 0; i < shots; i++) {
				float spread = shots == 1 ? 0f : (i / (float)(shots - 1) - 0.5f) * 0.6f;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, dir.RotatedBy(spread) * Main.rand.NextFloat(9f, 11f),
					ModContent.ProjectileType<PodSeed>(), Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
		}

		public override void PostDraw(Color lightColor) {
			for (int i = 0; i < (int)Projectile.ai[1]; i++) {
				Vector2 at = Projectile.Top + new Vector2((i - 2.5f) * 5f, -4f) - Main.screenPosition;
				Main.EntitySpriteDraw(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, 3, 3), new Color(255, 160, 200), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0);
			}
		}
	}

	public class PodSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.08f;
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.PinkTorch);
			}
		}
	}
}
