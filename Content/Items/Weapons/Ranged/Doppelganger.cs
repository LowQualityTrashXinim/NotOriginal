using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Every bullet is also fired from the point mirrored across the cursor, so both shots meet at the cursor.</summary>
	public class Doppelganger : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 26;
			Item.damage = 72;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 8;
			Item.useAnimation = 8;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item41;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 16f;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(3);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 muzzle = velocity.SafeNormalize(Vector2.UnitX) * 50f;
			if (Collision.CanHit(position, 0, 0, position + muzzle, 0, 0)) {
				position += muzzle;
			}
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);

			// Mirror the muzzle across the cursor. Cap the distance so the copy never starts absurdly far away.
			Vector2 cursor = Main.MouseWorld;
			Vector2 toCursor = cursor - position;
			if (toCursor.Length() > 700f) {
				toCursor = toCursor.SafeNormalize(Vector2.UnitX) * 700f;
			}
			Vector2 mirrored = cursor + toCursor;
			Vector2 mirroredVel = (cursor - mirrored).SafeNormalize(-Vector2.UnitX) * velocity.Length();
			Projectile.NewProjectile(source, mirrored, mirroredVel, type, damage, knockback, player.whoAmI);

			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 4; i++) {
					Dust.NewDustPerfect(mirrored, DustID.GemDiamond, Main.rand.NextVector2Circular(2, 2), 100, default, 0.9f).noGravity = true;
				}
			}
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentVortex, 10)
				.AddIngredient<EchoCrystal>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
