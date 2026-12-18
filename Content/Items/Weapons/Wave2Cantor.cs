using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using NotOriginal.Content.Items.Weapons;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Tidebreaker : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 52;
			Item.damage = 48;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 5.5f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<WaterWave>();
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.7f);
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Water, 0, 0, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}

		/// <summary>Every third swing is a tidal crash: two more waves fan out with the first.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.tideSwings % 3 == 0) {
				for (int k = -1; k <= 1; k += 2) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(k * 0.3f), type, damage, knockback, player.whoAmI);
				}
				SoundEngine.PlaySound(SoundID.Item84 with { Volume = 0.5f }, position);
			}
			return true;
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SirensCall : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 44;
			Item.damage = 38;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 10f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<SonicArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class TidalHymn : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 30;
			Item.damage = 40;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 10;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item85;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<HymnBubble>();
			Item.shootSpeed = 6f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddIngredient(ItemID.WaterBolt).AddTile(TileID.Bookcases).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CoralSpireStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 36;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<CoralSpire>();
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.FindSentryRestingSpot(type, out int worldX, out int worldY, out int _);
			int half = ContentSamples.ProjectilesByType[type].height / 2;
			Projectile.NewProjectileDirect(source, new Vector2(worldX, worldY - half), Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			player.UpdateMaxTurrets();
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddIngredient(ItemID.Coral, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
