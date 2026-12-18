using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hurls the maul into the sky; it falls on the cursor like a meteor.</summary>
	public class SkyfallMaul : ModItem
	{
		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 120;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 8f;
			Item.value = Item.sellPrice(gold: 9);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<MeteorMaul>();
			Item.shootSpeed = 12f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Projectile.NewProjectile(source, player.Center, new Vector2(player.direction * 3f, -14f), type, damage, knockback, player.whoAmI, target.X, target.Y);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.BeetleHusk, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Skyfall Maul. Rises out of sight, then falls on the target point (ai[0], ai[1]) and explodes.
	/// localAI[0]: 0 rising, 1 falling, 2 exploding.
	/// </summary>
	public class MeteorMaul : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.localAI[0] == 0f ? false : null;

		public override void AI() {
			Vector2 target = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			switch ((int)Projectile.localAI[0]) {
				case 0:
					Projectile.velocity.Y -= 0.6f;
					Projectile.rotation += 0.4f;
					if (Projectile.Center.Y < target.Y - 700f || Projectile.timeLeft < 200) {
						Projectile.localAI[0] = 1f;
						Projectile.Center = target + new Vector2(Main.rand.NextFloat(-60f, 60f), -650f);
						Projectile.velocity = (target - Projectile.Center).SafeNormalize(Vector2.UnitY) * 24f;
						for (int i = 0; i < Projectile.oldPos.Length; i++) {
							Projectile.oldPos[i] = Projectile.position;
						}
					}
					break;
				case 1:
					Projectile.rotation += 0.5f;
					Lighting.AddLight(Projectile.Center, 1f, 0.7f, 0.3f);
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.6f).noGravity = true;
					bool reached = Projectile.Center.Y >= target.Y - 8f;
					bool hitGround = Projectile.Center.Y > target.Y - 300f && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);
					if (reached || hitGround) {
						Explode();
					}
					break;
			}
		}

		private void Explode() {
			Projectile.localAI[0] = 2f;
			Projectile.velocity = Vector2.Zero;
			Projectile.alpha = 255;
			Projectile.Resize(180, 180);
			Projectile.timeLeft = 3;
			SoundEngine.PlaySound(SoundID.Item89, Projectile.Center);
			for (int i = 0; i < 40; i++) {
				Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.Torch : DustID.YellowStarDust, Main.rand.NextVector2Circular(9f, 9f), 100, default, 1.8f).noGravity = true;
			}
			if (Main.netMode != NetmodeID.Server) {
				Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, 5f, 6f, 15, 800f));
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Projectile.localAI[0] == 2f) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.localAI[0] == 1f ? new Color(255, 200, 140) : lightColor, Projectile.localAI[0] == 1f ? 0.5f : 0f, 0.05f);
			return false;
		}
	}
}
