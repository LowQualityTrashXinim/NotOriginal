using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.Items.Weapons
{
	/// <summary>Spawning helpers and per-player state for wave 6 weapons.</summary>
	public static class W6Shoot
	{
		public static Projectile Bolt(IEntitySource source, Vector2 pos, Vector2 vel, int damage, float kb, int owner, int color, int behaviour = 0, int split = 0, bool shard = false) {
			return Projectile.NewProjectileDirect(source, pos, vel, shard ? ModContent.ProjectileType<FShard>() : ModContent.ProjectileType<FOrb>(), damage, kb, owner, color, behaviour, split);
		}
	}

	public class Wave6WeaponPlayer : ModPlayer
	{
		public int riposteWindow;
		public bool riposteReady;
		public int bowCount;
		public bool umbraDark;
		public int geodeCount;

		public override void PostUpdate() {
			if (riposteWindow > 0) {
				riposteWindow--;
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (riposteWindow > 0) {
				riposteReady = true;
			}
		}
	}
}

// ============================== MELEE (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Clawpick : W5Sword
	{
		public override void SetDefaults() {
			Sword(17, 22, 4f, ItemRarityID.Blue, Item.sellPrice(silver: 60), 40);
			Item.pick = 59;
			Item.useTurn = true;
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 7f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 2; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedByRandom(0.3f) + new Vector2(0, -2f), damage / 2, 1f, player.whoAmI, HColor.Earth, 2);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class Wickblade : W5Sword
	{
		public override void SetDefaults() {
			Sword(25, 22, 4f, ItemRarityID.Green, Item.sellPrice(gold: 1), 44);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 5f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, (int)(damage * 0.4f), 1f, player.whoAmI, HColor.Wisp, 1);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class Mossmaul : W5Sword
	{
		public override void SetDefaults() {
			Sword(34, 32, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 52);
			Item.hammer = 70;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			for (int s = -1; s <= 1; s += 2) {
				Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Bottom + new Vector2(s * 20, -20), new Vector2(s * 8f, 0),
					ModContent.ProjectileType<FWave>(), damageDone / 2 + 1, 2f, player.whoAmI, HColor.Leaf);
				p.DamageType = DamageClass.Melee;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>If you're hit just after attacking, your next swing ripostes for triple damage.</summary>
	public class Riposte : W5Sword
	{
		public override void SetDefaults() => Sword(48, 14, 3f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 40);

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				player.GetModPlayer<Wave6WeaponPlayer>().riposteWindow = 20;
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.riposteReady) {
				w.riposteReady = false;
				modifiers.SourceDamage *= 3f;
				SoundEngine.PlaySound(SoundID.Item37, target.Center);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().riposteReady) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Silver, 0, 0, 100, default, 1.3f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Gearsaw : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 30;
			Item.damage = 60;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item23;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<GearsawProj>();
			Item.shootSpeed = 15f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Petalstorm : W5Sword
	{
		public override void SetDefaults() {
			Sword(82, 20, 5f, ItemRarityID.Lime, Item.sellPrice(gold: 7), 50);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 9f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 5; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedBy((i - 2) * 0.18f), (int)(damage * 0.35f), 1f, player.whoAmI, HColor.Petal, 1, 0, true);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class KhopeshOfKings : W5Sword
	{
		public override void SetDefaults() {
			Sword(115, 22, 5f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), 48);
			Item.shoot = ModContent.ProjectileType<OrbitingKhopesh>();
			Item.shootSpeed = 1f;
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, (int)(damage * 0.7f), knockback, player.whoAmI, velocity.ToRotation());
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings alternate between a sun disc and a crescent moon.</summary>
	public class UmbraEdge : W5Sword
	{
		public override void SetDefaults() {
			Sword(160, 16, 5f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), 58);
			Item.shoot = ModContent.ProjectileType<SunDisc>();
			Item.shootSpeed = 13f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.umbraDark = !w.umbraDark;
			int t = w.umbraDark ? ModContent.ProjectileType<CrescentMoon>() : ModContent.ProjectileType<SunDisc>();
			Projectile.NewProjectile(source, position, velocity * (w.umbraDark ? 1.2f : 1f), t, (int)(damage * 0.75f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings draw meridian lines through the cursor.</summary>
	public class Meridian : W5Sword
	{
		public override void SetDefaults() {
			Sword(185, 20, 6f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			bool horizontal = player.GetModPlayer<Wave6WeaponPlayer>().bowCount++ % 2 == 0;
			Vector2 half = horizontal ? new Vector2(420f, 0) : new Vector2(0, 420f);
			W5.Beam(source, at - half, at + half, (int)(damage * 0.8f), player.whoAmI, W5Style.Star, DamageClass.Melee, 14);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Each swing calls holy spears down at the cursor; every third calls a pillar of light.</summary>
	public class Apotheosis : W5Sword
	{
		public override void SetDefaults() {
			Sword(420, 18, 7f, ItemRarityID.Purple, Item.sellPrice(gold: 40), 70);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			for (int i = -1; i <= 1; i++) {
				Vector2 from = at + new Vector2(i * 80f + Main.rand.NextFloat(-20, 20), -700f);
				Projectile p = W6Shoot.Bolt(source, from, (at - from).SafeNormalize(Vector2.UnitY) * 22f, damage / 2, 2f, player.whoAmI, HColor.Holy, 3, 0, true);
				p.tileCollide = false;
				p.penetrate = 3;
			}
			if (player.GetModPlayer<Wave6WeaponPlayer>().bowCount++ % 3 == 2) {
				W5.Beam(source, at - new Vector2(0, 900f), at + new Vector2(0, 200f), damage * 2, player.whoAmI, W5Style.Light, DamageClass.Melee, 24);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Glowcap Shamblers. Hits release a spore cloud.</summary>
	public class ShamblersClub : W5Sword
	{
		public override void SetDefaults() => Sword(21, 30, 6f, ItemRarityID.Green, Item.sellPrice(silver: 80), 40);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer) {
				Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(),
					damageDone / 3 + 1, 0f, player.whoAmI, 0.8f);
				p.DamageType = DamageClass.Melee;
				p.timeLeft = 60;
			}
		}
	}

	/// <summary>Dropped by Echo Knights. Hits echo for 40%.</summary>
	public class EchoKnightsBlade : W5Sword
	{
		public override void SetDefaults() => Sword(50, 20, 5f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 46);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer) {
				Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					(int)(damageDone * 0.4f) + 1, 0f, player.whoAmI, target.whoAmI);
				p.DamageType = DamageClass.Melee;
			}
		}
	}
}

// ============================== RANGED (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class PebbleShotsling : W5Gun
	{
		public override void SetDefaults() {
			Gun(9, 28, AmmoID.None, 8f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item5, 26, 26);
			Item.useAmmo = AmmoID.None;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 4; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.85f, 1.1f), damage, knockback, player.whoAmI, HColor.Earth, 2);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddIngredient(ItemID.StoneBlock, 30).AddTile(TileID.Anvils).Register();
		}
	}

	public class WispfireBow : W5Gun
	{
		public override void SetDefaults() => Gun(22, 24, AmmoID.Arrow, 9f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item5, 22, 44);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Wisp, 1, 0, true);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class Thornspitter : W5Gun
	{
		public override void SetDefaults() => Gun(30, 20, AmmoID.Bullet, 10f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item11);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<SeedRound>(), damage, knockback, player.whoAmI, HColor.Leaf, 2);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Every third arrow is a piercing steel arrow for double damage.</summary>
	public class DuelistsLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(44, 22, AmmoID.Arrow, 11f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 24, 52);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (++player.GetModPlayer<Wave6WeaponPlayer>().bowCount % 3 != 0) {
				return true;
			}
			Projectile p = W6Shoot.Bolt(source, position, velocity * 1.3f, damage * 2, knockback * 2f, player.whoAmI, HColor.Steel, 3, 0, true);
			p.penetrate = 4;
			SoundEngine.PlaySound(SoundID.Item102, position);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Shots fired on the beat (shown by the ticking sparks) deal double damage.</summary>
	public class Escapement : W5Gun
	{
		public override void SetDefaults() => Gun(58, 12, AmmoID.Bullet, 12f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item11);

		private static bool OnBeat => Main.GameUpdateCount % 40 < 8;

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (OnBeat) {
				damage *= 2;
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.6f, Volume = 0.5f }, position);
			}
		}

		public override void HoldItem(Player player) {
			if (OnBeat && Main.GameUpdateCount % 40 == 0) {
				for (int i = 0; i < 6; i++) {
					Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 24f, -6f), DustID.Copper, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1f).noGravity = true;
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PollenCannon : W5Gun
	{
		public override void SetDefaults() {
			Gun(80, 30, AmmoID.None, 10f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item61, 54, 26);
			Item.useAmmo = AmmoID.None;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Petal, 2, 6);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Arrows that hit call a sunbeam down on the target.</summary>
	public class SunbargeBow : W5Gun
	{
		public override void SetDefaults() => Gun(95, 22, AmmoID.Arrow, 12f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item5, 24, 54);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<SunArrow>(), damage, knockback, player.whoAmI, HColor.Sand, 0);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CoronaRifle : W5Gun
	{
		public override void SetDefaults() => Gun(145, 16, AmmoID.Bullet, 14f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item40, 62, 26);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CoronaRound>(), damage, knockback, player.whoAmI, HColor.Eclipse, 3);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bullets that hit bounce on to the next nearest enemy, up to twice.</summary>
	public class SextantGun : W5Gun
	{
		public override void SetDefaults() => Gun(150, 10, AmmoID.Bullet, 13f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item41);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<SextantRound>(), damage, knockback, player.whoAmI, HColor.Star, 0, 2);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class LastRites : W5Gun
	{
		public override void SetDefaults() => Gun(330, 14, AmmoID.Bullet, 14f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item92, 64, 28);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Holy, 3, 3, true);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Mirage Jackals. Throws three fangs.</summary>
	public class JackalFangs : W5Gun
	{
		public override void SetDefaults() {
			Gun(14, 20, AmmoID.None, 11f, ItemRarityID.Green, Item.sellPrice(silver: 80), SoundID.Item1, 24, 24);
			Item.useAmmo = AmmoID.None;
			Item.noUseGraphic = true;
			Item.useStyle = ItemUseStyleID.Swing;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedBy(i * 0.12f), damage, knockback, player.whoAmI, HColor.Sand, 0, 0, true);
			}
			return false;
		}
	}

	/// <summary>Dropped by Echo Archers. Arrows split into two echoes partway through their flight.</summary>
	public class HollowLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(40, 24, AmmoID.Arrow, 10f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 22, 48);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			for (int s = -1; s <= 1; s += 2) {
				Projectile p = W6Shoot.Bolt(source, position, velocity.RotatedBy(s * 0.1f), (int)(damage * 0.5f), knockback, player.whoAmI, HColor.Eclipse, 1, 0, true);
				p.alpha = 100;
			}
			return false;
		}
	}
}

// ============================== MAGIC (13) ==============================
namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class GeodeWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(16, 6, 24, ModContent.ProjectileType<FShard>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item43);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Eclipse, 0, 4, true);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddIngredient(ItemID.Amethyst, 3).AddTile(TileID.Anvils).Register();
		}
	}

	public class WispLantern : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(20, 9, 26, ModContent.ProjectileType<FOrb>(), 5f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item8);
			Item.width = 22;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedBy(i * 0.4f), damage, knockback, player.whoAmI, HColor.Wisp, 1);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class WildgrowthTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(30, 10, 26, ModContent.ProjectileType<FWave>(), 9f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			float dir = Main.MouseWorld.X < player.Center.X ? -1f : 1f;
			Projectile p = Projectile.NewProjectileDirect(source, player.Bottom + new Vector2(dir * 20f, -20f), new Vector2(dir * 9f, 0), type, damage, knockback, player.whoAmI, HColor.Leaf);
			p.DamageType = DamageClass.Magic;
			p.timeLeft = 70;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class FeintTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(46, 10, 20, ModContent.ProjectileType<FOrb>(), 10f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity.RotatedByRandom(1.2f), damage, knockback, player.whoAmI, HColor.Steel, 4);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class ChronoSpark : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(56, 10, 18, ModContent.ProjectileType<FOrb>(), 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item9);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile p = W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Brass, 5);
			p.penetrate = 4;
			p.timeLeft = 70;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Petals that heal you 1 life when they hit.</summary>
	public class BloomheartStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(72, 12, 22, ModContent.ProjectileType<HealPetal>(), 9f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item8);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.15f), type, damage, knockback, player.whoAmI, HColor.Petal, 1);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Mummified hands burst from the ground under the cursor.</summary>
	public class BookOfTheDead : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(105, 14, 24, ModContent.ProjectileType<BoneHand>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item103);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			for (int i = -1; i <= 1; i++) {
				float x = at.X + i * 40f;
				float y = Common.Utilities.WorldHelper.TryFindGround(x, at.Y, out float g) ? g + 20f : at.Y + 40f;
				Projectile p = Projectile.NewProjectileDirect(source, new Vector2(x, y), new Vector2(0, -8f), type, damage, 6f, player.whoAmI);
				p.DamageType = DamageClass.Magic;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>A flare that bursts into eclipse fire and three homing moths.</summary>
	public class DuskflareTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(150, 16, 24, ModContent.ProjectileType<Duskflare>(), 12f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Bolts blink out and reappear behind the nearest enemy.</summary>
	public class AtlasOfElsewhere : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(175, 12, 14, ModContent.ProjectileType<FOrb>(), 10f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Star, 6);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Writes five rings of scripture around the cursor that go off one after another.</summary>
	public class ScriptureOfSilence : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(380, 30, 30, ModContent.ProjectileType<DelayedBurst>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item29);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			for (int i = 0; i < 5; i++) {
				Vector2 spot = i == 0 ? at : at + (MathHelper.TwoPi * i / 4f).ToRotationVector2() * 110f;
				Projectile p = Projectile.NewProjectileDirect(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI, 15 + i * 8, 90f, (int)W5Style.Light);
				p.DamageType = DamageClass.Magic;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Sapling Sprites. Twigs that snap into two splinters.</summary>
	public class TwigsnapWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(11, 5, 22, ModContent.ProjectileType<FShard>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item8);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Leaf, 0, 2, true);
			return false;
		}
	}

	/// <summary>Dropped by Ink Phantoms. Quills pass through walls and ink enemies.</summary>
	public class PhantomQuill : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(68, 8, 12, ModContent.ProjectileType<FShard>(), 12f, ItemRarityID.Lime, Item.sellPrice(gold: 6), SoundID.Item8);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile p = W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Ink, 0, 0, true);
			p.tileCollide = false;
			p.penetrate = 2;
			return false;
		}
	}

	/// <summary>Dropped by Sun Priests. A slow sun that pulses light as it travels.</summary>
	public class Sunstaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(90, 18, 32, ModContent.ProjectileType<PulsingSun>(), 4f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item20);
	}
}

// ============================== SUMMON (13) ==============================
namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class BurrowlingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(12, ModContent.BuffType<BurrowlingBuff>(), ModContent.ProjectileType<BurrowlingMinion>(), ItemRarityID.Blue, Item.sellPrice(silver: 60));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class KeepersCenser : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(20, ModContent.ProjectileType<KeeperLantern>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class MosslingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(26, ModContent.BuffType<MosslingBuff>(), ModContent.ProjectileType<MosslingMinion>(), ItemRarityID.Orange, Item.sellPrice(gold: 2));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class SquiresBanner : W5MinionStaff
	{
		public override void SetDefaults() => Staff(40, ModContent.BuffType<SquireBuff>(), ModContent.ProjectileType<SquireMinion>(), ItemRarityID.LightRed, Item.sellPrice(gold: 3));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ClockworkSentryRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(52, ModContent.ProjectileType<ClockSentry>(), ItemRarityID.Pink, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PodStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(62, ModContent.ProjectileType<PodSentry>(), ItemRarityID.Lime, Item.sellPrice(gold: 7));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CanopicStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(85, ModContent.ProjectileType<CanopicJar>(), ItemRarityID.Yellow, Item.sellPrice(gold: 9));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MothlightStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(110, ModContent.BuffType<MothBuff>(), ModContent.ProjectileType<MothMinion>(), ItemRarityID.Cyan, Item.sellPrice(gold: 12));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CompassRoseStaff : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(140, ModContent.ProjectileType<CompassSentry>(), ItemRarityID.Red, Item.sellPrice(gold: 15));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ChoirOfTheForsaken : W5MinionStaff
	{
		public override void SetDefaults() => Staff(260, ModContent.BuffType<ChoirBuff>(), ModContent.ProjectileType<ChoirAngel>(), ItemRarityID.Purple, Item.sellPrice(gold: 40));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Bell Wraiths. A floating bell that tolls when enemies come close.</summary>
	public class Wraithbell : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(26, ModContent.ProjectileType<WraithbellSentry>(), ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 50));
	}

	/// <summary>Dropped by Clockwork Drones.</summary>
	public class DroneRemote : W5MinionStaff
	{
		public override void SetDefaults() => Staff(50, ModContent.BuffType<RemoteDroneBuff>(), ModContent.ProjectileType<RemoteDrone>(), ItemRarityID.Pink, Item.sellPrice(gold: 4));
	}

	/// <summary>Dropped by Mirror Shades.</summary>
	public class ShadeWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ShadeWhipProjectile>(), 230, 3f, 5f, 26);
			Item.rare = ItemRarityID.Purple;
			Item.value = Item.sellPrice(gold: 20);
		}

		public override bool MeleePrefix() => true;
	}
}
