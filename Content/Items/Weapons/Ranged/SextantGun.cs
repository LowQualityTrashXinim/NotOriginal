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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bullets bounce on to the next enemy. A bullet that strikes three enemies joins them in a triangle of starlight.</summary>
	public class SextantGun : W5Gun
	{
		public override void SetDefaults() => Gun(150, 10, AmmoID.Bullet, 13f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item41);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<SextantBullet>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>
	/// Sextant Gun round: bounces to the next enemy up to twice. Once it has struck three different enemies,
	/// starlight lines join them into a triangle that hits everything along its edges.
	/// </summary>
	public class SextantBullet : ModProjectile
	{
		private readonly Vector2[] hits = new Vector2[3];
		private int hitCount;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 0.9f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (hitCount < 3) {
				hits[hitCount++] = target.Center;
			}
			if (hitCount == 3) {
				hitCount = 4; // only once
				for (int i = 0; i < 3; i++) {
					W5.Beam(Projectile.GetSource_FromThis(), hits[i], hits[(i + 1) % 3], Projectile.damage, Projectile.owner, W5Style.Star, DamageClass.Ranged, 18);
				}
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f }, target.Center);
				return;
			}
			NPC next = W5.ClosestExcept(target.Center, 600f, target.whoAmI);
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Math.Max(12f, Projectile.velocity.Length());
				Projectile.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 230, 255, 150), 0.5f, 0.1f);
			return false;
		}
	}
}
