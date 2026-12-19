using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class FireflyJar : ModItem
	{
		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 26;
			Item.damage = 13;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 6;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<Firefly>();
			Item.shootSpeed = 4f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.8f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersIris>(5).AddIngredient(ItemID.Firefly, 3).AddIngredient(ItemID.Bottle).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Firefly Jar firefly: wanders, then seeks enemies.</summary>
	public class Firefly : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.ai[0]++;
			NPC target = Projectile.ai[0] > 15 ? TargetingHelper.ClosestTarget(Projectile.Center, 400f) : null;
			if (target != null) {
				Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 7f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.07f);
			}
			else {
				Projectile.velocity = Projectile.velocity.RotatedBy(System.Math.Sin(Projectile.ai[0] * 0.2f + Projectile.whoAmI) * 0.08f);
			}
			Projectile.frame = (int)(Projectile.ai[0] / 5) % 2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.5f, 0.1f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
