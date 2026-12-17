using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Thornpike : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 40);
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 26;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = 14;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 3.5f;
			Item.shoot = ModContent.ProjectileType<ThornpikeProjectile>();
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddTile(TileID.WorkBenches).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class AcornSlingshot : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 28;
			Item.damage = 9;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2.5f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<AcornShot>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.Acorn, 5).AddTile(TileID.WorkBenches).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class VerdantWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 12;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 5;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<VerdantLeaf>();
			Item.shootSpeed = 8f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.FallenStar, 2).AddTile(TileID.WorkBenches).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class BriarWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BriarWhipProjectile>(), 10, 1.5f, 4f, 30);
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 40);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddIngredient(ItemID.Vine).AddTile(TileID.WorkBenches).Register();
		}
	}
}
