using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class LexiconGlaive : ModItem
	{
		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 80;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 15;
			Item.useAnimation = 15;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<LexiconGlaiveProjectile>();
			Item.shootSpeed = 14f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ReverbHammer : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 60;
			Item.damage = 105;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 9f;
			Item.value = Item.sellPrice(gold: 9);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.25f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer && player.ownedProjectileCounts[ModContent.ProjectileType<ReverbShockwave>()] < 2) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<ReverbShockwave>(),
					(int)(hit.SourceDamage * 0.5f), 4f, player.whoAmI);
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = -0.4f }, target.Center);
			}
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(15)
				.AddIngredient(ItemID.BeetleHusk, 8)
				.AddIngredient<ArchiveFragment>(8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class QuillRepeater : ModItem
	{
		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 24;
			Item.damage = 62;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 12f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<InkQuill>();
		}

		public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Encore : ModItem
	{
		private int shotCount;

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 54;
			Item.damage = 85;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 14f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			shotCount++;
			if (shotCount >= 4) {
				shotCount = 0;
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item105 with { Volume = 0.6f }, player.Center);
				for (int i = -2; i <= 2; i++) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.18f) * 0.8f, ModContent.ProjectileType<EchoArrow>(),
						(int)(damage * 0.6f), knockback * 0.5f, player.whoAmI);
				}
			}
			return true; // the normal arrow fires too
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentVortex, 10)
				.AddIngredient<SirenScale>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class UnfinishedManuscript : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 32;
			Item.damage = 70;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 12;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ManuscriptPage>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, i);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}

	public class LastWord : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 48;
			Item.damage = 300;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 30;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item117;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<LastWordGlyph>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Projectile.NewProjectile(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirrorEssence>(12)
				.AddIngredient(ItemID.LunarBar, 10)
				.AddIngredient<ArchiveFragment>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class Erratum : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ErratumProjectile>(), 70, 3f, 4.5f, 30);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 6);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ConductorsBaton : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 85;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 12);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<Buffs.ChoristerBuff>();
			Item.shoot = ModContent.ProjectileType<ChoristerMinion>();
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer).originalDamage = Item.damage;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar, 12)
				.AddIngredient(ItemID.FragmentStardust, 10)
				.AddIngredient<ArchiveFragment>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
