using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Five notes, spaced like a musical staff, that converge on the cursor.</summary>
	public class Requiem : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 34;
			Item.damage = 135;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 15;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item26;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<RequiemNote>();
			Item.shootSpeed = 14f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 cursor = Main.MouseWorld;
			Vector2 perp = velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			for (int i = -2; i <= 2; i++) {
				Vector2 start = position + perp * i * 22f;
				Vector2 vel = (cursor - start).SafeNormalize(Vector2.UnitX) * velocity.Length();
				Projectile.NewProjectile(source, start, vel, type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentNebula, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Requiem note: flies straight to where the cursor was, piercing once.</summary>
	public class RequiemNote : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/SonicNote";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = (float)System.Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.35f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 230, 255);
	}
}
