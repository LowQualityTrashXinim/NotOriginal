using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using NotOriginal.Content.Items.Weapons;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Mycelium : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 10;
			ItemID.Sets.GamepadSmartQuickReach[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useTime = 25;
			Item.useAnimation = 25;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.UseSound = SoundID.Item1;
			Item.damage = 20;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.knockBack = 3f;
			Item.channel = true;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
			Item.shoot = ModContent.ProjectileType<MyceliumYoyo>();
			Item.shootSpeed = 16f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Shroomshot : ModItem
	{
		public override void SetDefaults() {
			Item.width = 46;
			Item.height = 20;
			Item.damage = 18;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = false;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 9f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.Bullet) {
				type = ModContent.ProjectileType<SporeRound>();
				// Every eighth round is a giant one that leaves a spore cloud (see SporeRound).
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				if (++w.shroomShots % 8 == 0) {
					player.GetModPlayer<Wave6WeaponPlayer>().shroomShots = 0;
					damage = (int)(damage * 1.5f);
					giantNext = true;
				}
			}
		}

		public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.Musket).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.TheUndertaker).AddTile(TileID.Anvils).Register();
		}

		private bool giantNext;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (!giantNext) {
				return true;
			}
			giantNext = false;
			Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
			p.scale = 1.6f;
			return false;
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class SporeWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 17;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 8;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item34;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<FriendlySporeCloud>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Casting while standing in one of your own spore clouds consumes it: five seeker spores burst out instead.
			foreach (Projectile c in Main.ActiveProjectiles) {
				if (c.type == type && c.owner == player.whoAmI && Vector2.Distance(c.Center, player.Center) < 70f) {
					c.Kill();
					for (int i = 0; i < 5; i++) {
						Projectile s = Projectile.NewProjectileDirect(source, player.Center, Main.rand.NextVector2CircularEdge(5f, 5f), ModContent.ProjectileType<SeekerSpore>(),
							damage, 0f, player.whoAmI);
						s.DamageType = DamageClass.Magic;
					}
					SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.5f }, player.Center);
					return false;
				}
			}
			// The cloud appears at the cursor, up to 420 px away.
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 420f) {
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 420f;
			}
			Projectile p = Projectile.NewProjectileDirect(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI, 1.3f);
			p.timeLeft = 150;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.GlowingMushroom, 10).AddTile(TileID.Anvils).Register();
		}
	}
}

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class GlowcapStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 11;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<GlowcapBuff>();
			Item.shoot = ModContent.ProjectileType<GlowcapMinion>();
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
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}
}
