using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class BellmouthBlunderbuss : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 22;
			Item.damage = 13;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 40;
			Item.useAnimation = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 5f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item36;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 9f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Point blank: every pellet and slug deals 50% more to enemies within 140 px of where it was fired.
			for (int i = 0; i < 4; i++) {
				Projectile b = Projectile.NewProjectileDirect(source, position, velocity.RotatedByRandom(0.22f) * Main.rand.NextFloat(0.85f, 1.1f), type, damage, knockback, player.whoAmI);
				b.GetGlobalProjectile<Wave5GlobalProjectile>().pointBlankFrom = position;
			}
			Projectile slug = Projectile.NewProjectileDirect(source, position, velocity * 0.85f, ModContent.ProjectileType<MoltenSlug>(), (int)(damage * 1.5f), knockback, player.whoAmI);
			slug.GetGlobalProjectile<Wave5GlobalProjectile>().pointBlankFrom = position;
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Blunderbuss molten slug: arcs and sets enemies on fire.</summary>
	public class MoltenSlug : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.12f;
			Projectile.rotation += 0.3f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.05f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire3, 180);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
