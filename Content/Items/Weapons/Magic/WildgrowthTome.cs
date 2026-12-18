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
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>A vine crawls along the ground toward the cursor, planting three blooms that burst when enemies come near.</summary>
	public class WildgrowthTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(30, 12, 30, ModContent.ProjectileType<GrowthVine>(), 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			float dir = Main.MouseWorld.X < player.Center.X ? -1f : 1f;
			Projectile.NewProjectile(source, player.Bottom + new Vector2(dir * 16f, -18f), new Vector2(dir * 7f, 0), type, damage / 2, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Wildgrowth Tome: a vine that crawls along the ground, planting a bloom every 70 px (three in all).</summary>
	public class GrowthVine : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 80;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.6f, 10f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1; // the sprite faces right
			Projectile.localAI[0] += Math.Abs(Projectile.velocity.X);
			if (Projectile.localAI[0] >= 70f) {
				Projectile.localAI[0] = 0f;
				if (Projectile.owner == Main.myPlayer && Projectile.ai[0]++ < 3) {
					R2.Spawn(Projectile, Projectile.Bottom - new Vector2(0, 12), Vector2.Zero, ModContent.ProjectileType<VineBloom>(), Projectile.damage * 2, 3f);
				}
			}
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 4), Projectile.width, 4, DustID.Grass, 0, -1f);
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				Projectile.velocity.Y = -4f; // climb over small steps
				Projectile.velocity.X = oldVelocity.X;
			}
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}

	/// <summary>A bloom that bursts when an enemy comes near (or after 8 s).</summary>
	public class VineBloom : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 480;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.scale = Math.Min(1f, ++Projectile.localAI[0] / 15f);
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.5f);
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] > 20 && TargetingHelper.ClosestTarget(Projectile.Center, 70f) != null) {
				Projectile.Kill();
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 80f, Projectile.damage, 4f, Projectile.owner, W5Style.Petal, DamageClass.Magic);
			}
		}
	}
}
