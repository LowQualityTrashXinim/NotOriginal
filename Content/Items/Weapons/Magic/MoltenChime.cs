using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class MoltenChime : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 24;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 14;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item20;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ChimeProjectile>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 500f) {
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 500f;
			}
			Projectile.NewProjectile(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Molten Chime: hangs at the cursor and tolls three ember rings (magic shockwaves).</summary>
	public class ChimeProjectile : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.3f) * 0.3f;
			if (Projectile.ai[0] % 30 == 10) {
				SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.5f, Pitch = 0.2f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 2f, Projectile.owner);
					p.DamageType = DamageClass.Magic;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.35f, 0.1f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * (Projectile.timeLeft < 15 ? Projectile.timeLeft / 15f : 1f);
	}
}
