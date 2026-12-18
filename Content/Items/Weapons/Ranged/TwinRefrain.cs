using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class TwinRefrain : ModItem
	{
		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 24;
			Item.damage = 36;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 14;
			Item.useAnimation = 14;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 11f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 muzzle = velocity.SafeNormalize(Vector2.UnitX) * 40f;
			if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0)) {
				position += muzzle;
			}
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.12f) * 0.85f, ModContent.ProjectileType<EchoBullet>(), (int)(damage * 0.6f), knockback * 0.5f, player.whoAmI);
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(12)
				.AddIngredient(ItemID.HallowedBar, 10)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	/// <summary>Twin Refrain's translucent echo bullet. Gently homes after a short delay.</summary>
	public class EchoBullet : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 1;
			Projectile.alpha = 80;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 12) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 350f, true);
				if (target != null) {
					float speed = Projectile.velocity.Length();
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * speed;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.06f).SafeNormalize(Vector2.UnitX) * speed;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.3f, 0.25f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 170, 255, 60), 0.5f, 0.1f);
			return false;
		}
	}
}
