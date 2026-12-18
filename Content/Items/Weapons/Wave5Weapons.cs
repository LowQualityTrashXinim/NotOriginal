using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Players;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

// ============================== MELEE (13) ==============================
namespace NotOriginal.Content.Items.Weapons.Melee
{
	public abstract class W5Sword : ModItem
	{
		protected void Sword(int damage, int useTime, float knockback, int rare, int value, int size = 44) {
			Item.width = size;
			Item.height = size;
			Item.damage = damage;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = knockback;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}
	}

	/// <summary>Waiting between swings (up to 2 s) charges the next swing to up to double damage.</summary>
	public class HeartwoodSplitter : W5Sword
	{
		public override void SetDefaults() {
			Sword(18, 28, 6f, ItemRarityID.Blue, Item.sellPrice(silver: 50), 40);
			Item.autoReuse = false;
		}

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				Wave5Player w5 = player.GetModPlayer<Wave5Player>();
				w5.StartSplitterSwing(Item.useAnimation);
				if (w5.splitterCharge >= 1f) {
					SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.6f }, player.Center);
				}
			}
			return null;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0 && player.GetModPlayer<Wave5Player>().SplitterReadiness(Item.useAnimation) >= 1f && Main.rand.NextBool(8)) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.WoodFurniture, 0, -1f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= 1f + player.GetModPlayer<Wave5Player>().splitterCharge;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}

	public class GlowcapMace : W5Sword
	{
		public override void SetDefaults() => Sword(22, 26, 6.5f, ItemRarityID.Green, Item.sellPrice(gold: 1), 40);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer) {
				Vector2 v = new Vector2(player.direction * Main.rand.NextFloat(3f, 5f), -Main.rand.NextFloat(5f, 7f));
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, v, ModContent.ProjectileType<BouncingCap>(), (int)(damageDone * 0.6f) + 1, 2f, player.whoAmI);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GlowingMushroom).noGravity = true;
			}
			// Swing through a bouncing cap to bat it at the nearest enemy for double damage.
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.ModProjectile is BouncingCap cap && !cap.Batted && p.Hitbox.Intersects(hitbox)) {
					NPC t = TargetingHelper.ClosestTarget(p.Center, 600f);
					Vector2 dir = t != null ? (t.Center - p.Center).SafeNormalize(Vector2.UnitX) : new Vector2(player.direction, -0.3f);
					cap.Bat(dir * 15f);
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Each swing lunges you forward; hits during the lunge deal 30% more.</summary>
	public class SandstrideScimitar : W5Sword
	{
		public override void SetDefaults() => Sword(24, 22, 4f, ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted && player.whoAmI == Main.myPlayer) {
				Wave5Player w5 = player.GetModPlayer<Wave5Player>();
				if (Math.Abs(player.velocity.X) < 9f) {
					player.velocity.X = player.direction * 9f;
				}
				w5.lungeTimer = 14;
				for (int i = 0; i < 6; i++) {
					Dust.NewDustDirect(player.BottomLeft - new Vector2(0, 8), player.width, 8, DustID.Sand, -player.direction * 2f, -1f).noGravity = true;
				}
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (player.GetModPlayer<Wave5Player>().lungeTimer > 0) {
				modifiers.SourceDamage *= 1.3f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Hits heat the blade; at 6 heat the next swing hurls a molten arc.</summary>
	public class Forgebrand : W5Sword
	{
		public override void SetDefaults() {
			Sword(30, 24, 5f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 46);
			Item.shoot = ModContent.ProjectileType<MoltenArc>();
			Item.shootSpeed = 9f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.forgeHeat = Math.Min(6, w5.forgeHeat + 1);
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			if (w5.forgeHeat < 6) {
				return false;
			}
			w5.forgeHeat = 0;
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.5f), knockback, player.whoAmI);
			SoundEngine.PlaySound(SoundID.Item45, player.Center);
			return false;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			int heat = player.GetModPlayer<Wave5Player>().forgeHeat;
			if (Main.rand.Next(8) < heat) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Torch, 0, 0, 100, default, 1.3f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}

	public abstract class W5SpearItem : ModItem
	{
		protected void Spear(int damage, int useAnimation, int shoot, int rare, int value) {
			Item.width = 48;
			Item.height = 48;
			Item.rare = rare;
			Item.value = value;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = useAnimation;
			Item.useTime = useAnimation + 2;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = damage;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 4f;
			Item.shoot = shoot;
		}

		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}
	}

	/// <summary>Every third thrust rides the riptide: you surge forward with the thrust, briefly untouchable.</summary>
	public class RiptideTrident : W5SpearItem
	{
		public override void SetDefaults() => Spear(42, 24, ModContent.ProjectileType<RiptideTridentProjectile>(), ItemRarityID.LightRed, Item.sellPrice(gold: 3));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.riptideCount % 3 == 0) {
				player.velocity = velocity.SafeNormalize(Vector2.UnitX) * 12f;
				player.GiveImmuneTimeForCollisionAttack(18);
				SoundEngine.PlaySound(SoundID.Item84 with { Volume = 0.6f }, player.Center);
				for (int k = 0; k < 14; k++) {
					Dust.NewDustDirect(player.position, player.width, player.height, DustID.Water, -player.velocity.X * 0.3f, -player.velocity.Y * 0.3f, 100, default, 1.3f).noGravity = true;
				}
				Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.3f), knockback, player.whoAmI);
				return false;
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Each swing adds a circling mote (up to 5); with 5, the next swing launches them all.</summary>
	public class GlimmerSaber : W5Sword
	{
		public override void SetDefaults() {
			Sword(46, 20, 4f, ItemRarityID.LightRed, Item.sellPrice(gold: 3));
			Item.shoot = ModContent.ProjectileType<PixieMote>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int circling = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0f) {
					circling++;
				}
			}
			if (circling >= 5) {
				Vector2 aim = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0f) {
						p.ai[0] = 1f;
						p.velocity = aim.RotatedByRandom(0.25f) * 16f;
						p.damage = damage;
						p.netUpdate = true;
					}
				}
				SoundEngine.PlaySound(SoundID.Item9, player.Center);
			}
			else {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage / 2, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(12).AddIngredient(ItemID.PixieDust, 10).AddTile(TileID.Anvils).Register();
		}
	}

	public class Hoarfrost : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.Yoyo[Type] = true;
			ItemID.Sets.GamepadExtraRange[Type] = 15;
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
			Item.damage = 56;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.knockBack = 3f;
			Item.channel = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 5);
			Item.shoot = ModContent.ProjectileType<HoarfrostYoyo>();
			Item.shootSpeed = 16f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ReturningRefrain : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.damage = 60;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<RefrainBoomerang>();
			Item.shootSpeed = 15f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Kills ink the blade; the next 3 swings send out ink waves.</summary>
	public class Palimpsest : W5Sword
	{
		public override void SetDefaults() {
			Sword(88, 20, 5f, ItemRarityID.Lime, Item.sellPrice(gold: 7), 50);
			Item.shoot = ModContent.ProjectileType<InkWave>();
			Item.shootSpeed = 11f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life <= 0) {
				player.GetModPlayer<Wave5Player>().inkSwings = 3;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			if (w5.inkSwings <= 0) {
				return false;
			}
			w5.inkSwings--;
			Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 0.8f), knockback, player.whoAmI);
			return false;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave5Player>().inkSwings > 0 && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Shadowflame).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(10).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Hurls the maul into the sky; it falls on the cursor like a meteor.</summary>
	public class SkyfallMaul : ModItem
	{
		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 120;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 8f;
			Item.value = Item.sellPrice(gold: 9);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.shoot = ModContent.ProjectileType<MeteorMaul>();
			Item.shootSpeed = 12f;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Projectile.NewProjectile(source, player.Center, new Vector2(player.direction * 3f, -14f), type, damage, knockback, player.whoAmI, target.X, target.Y);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.BeetleHusk, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Sun discs by day, crescent moons by night.</summary>
	public class Eventide : W5Sword
	{
		public override void SetDefaults() {
			Sword(175, 16, 5f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);
			Item.shoot = ModContent.ProjectileType<SunDisc>();
			Item.shootSpeed = 12f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (!Main.dayTime) {
				type = ModContent.ProjectileType<CrescentMoon>();
				velocity *= 1.2f;
			}
			damage = (int)(damage * 0.8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentSolar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class Mirrorpike : W5SpearItem
	{
		public override void SetDefaults() => Spear(260, 20, ModContent.ProjectileType<MirrorpikeProjectile>(), ItemRarityID.Purple, Item.sellPrice(gold: 25));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			Projectile.NewProjectile(source, position, -velocity, type, damage, knockback, player.whoAmI, 0f, 0f, 1f);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Swings place points of light; every third swing joins them into a burning triangle.</summary>
	public class Genesis : W5Sword
	{
		public override void SetDefaults() {
			Sword(340, 18, 6f, ItemRarityID.Purple, Item.sellPrice(gold: 30), 64);
			Item.shoot = ModContent.ProjectileType<GenesisPoint>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 point = Main.MouseWorld;
			Vector2 off = point - player.Center;
			if (off.Length() > 600f) {
				point = player.Center + off.SafeNormalize(Vector2.UnitX) * 600f;
			}
			Projectile.NewProjectile(source, point, Vector2.Zero, type, damage / 3, 0f, player.whoAmI);
			Vector2[] tri = player.GetModPlayer<Wave5Player>().AddGenesisPoint(point);
			if (tri != null) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI) {
						p.Kill();
					}
				}
				for (int i = 0; i < 3; i++) {
					W5.Beam(source, tri[i], tri[(i + 1) % 3], damage * 2, player.whoAmI, W5Style.Light, DamageClass.Melee, 30);
				}
				SoundEngine.PlaySound(SoundID.Item122, (tri[0] + tri[1] + tri[2]) / 3f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== RANGED (13) ==============================
namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public abstract class W5Gun : ModItem
	{
		protected void Gun(int damage, int useTime, int ammo, float speed, int rare, int value, Terraria.Audio.SoundStyle sound, int width = 50, int height = 24) {
			Item.width = width;
			Item.height = height;
			Item.damage = damage;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = sound;
			Item.autoReuse = true;
			Item.useAmmo = ammo;
			Item.shoot = ammo == AmmoID.Arrow ? ProjectileID.WoodenArrowFriendly : ammo == AmmoID.Bullet ? ProjectileID.Bullet : ProjectileID.PurificationPowder;
			Item.shootSpeed = speed;
		}
	}

	/// <summary>3-arrow bursts; consecutive hits on one target add +2 damage each (up to +10).</summary>
	public class WoodpeckerRepeater : W5Gun
	{
		public override void SetDefaults() {
			Gun(8, 4, AmmoID.Arrow, 9f, ItemRarityID.Blue, Item.sellPrice(silver: 50), SoundID.Item5, 22, 40);
			Item.useAnimation = 12;
			Item.reuseDelay = 20;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}

	public class SporeMortar : W5Gun
	{
		public override void SetDefaults() {
			Gun(20, 34, AmmoID.None, 9f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item61, 46, 26);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<MushroomBomb>();
		}

		// Right-click detonates every bomb you have out.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.ownedProjectileCounts[Item.shoot] > 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class Sidewinder : W5Gun
	{
		public override void SetDefaults() => Gun(20, 22, AmmoID.Arrow, 8f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item5, 22, 44);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<SandSerpent>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Cactus, 10).AddTile(TileID.Anvils).Register();
		}
	}

	public class Cinderspitter : W5Gun
	{
		public override void SetDefaults() {
			Gun(22, 6, AmmoID.Gel, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item34, 50, 22);
			Item.useAnimation = 18;
			Item.shoot = ModContent.ProjectileType<StickyEmber>();
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool(3);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<StickyEmber>();
			velocity = velocity.RotatedByRandom(0.15f) * Main.rand.NextFloat(0.85f, 1.1f);
			position += velocity.SafeNormalize(Vector2.Zero) * 30f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}

	public class LeviathanHarpoon : W5Gun
	{
		public override void SetDefaults() {
			Gun(48, 30, AmmoID.None, 16f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item10, 52, 22);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<LeviathanHarpoonProj>();
			Item.autoReuse = false;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddIngredient(ItemID.Chain, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Three bullets in a turning triangle that meet at the cursor.</summary>
	public class Kaleidoscope : W5Gun
	{
		public override void SetDefaults() => Gun(30, 16, AmmoID.Bullet, 11f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item11);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.kaleidoAngle += 0.7f;
			Vector2 aim = Main.MouseWorld;
			// Tag the volley: if all three bullets hit the same enemy, it bursts into a prism (see Wave5GlobalProjectile).
			Wave6WeaponPlayer w6 = player.GetModPlayer<Wave6WeaponPlayer>();
			w6.kaleidoVolley = (w6.kaleidoVolley + 1) % 100000;
			for (int i = 0; i < 3; i++) {
				Vector2 from = position + (w5.kaleidoAngle + MathHelper.TwoPi * i / 3f).ToRotationVector2() * 22f;
				Vector2 v = (aim - from).SafeNormalize(velocity.SafeNormalize(Vector2.UnitX)) * velocity.Length();
				Projectile b = Projectile.NewProjectileDirect(source, from, v, type, damage, knockback, player.whoAmI);
				b.GetGlobalProjectile<Wave5GlobalProjectile>().kaleidoVolley = w6.kaleidoVolley;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddRecipeGroup(RecipeGroupID.IronBar, 8).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Bullets leave a frozen trail (see Wave5GlobalProjectile).</summary>
	public class FrostboreRifle : W5Gun
	{
		public override void SetDefaults() => Gun(64, 26, AmmoID.Bullet, 13f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item40, 62, 24);

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>A bullet that kills bursts out of the body toward the nearest enemy (see Wave5GlobalProjectile).</summary>
	public class EchoChamber : W5Gun
	{
		public override void SetDefaults() => Gun(44, 9, AmmoID.Bullet, 10f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item41, 50, 26);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(14).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Arrows become glyphs; every fifth is a heavy full stop that explodes.</summary>
	public class Typesetter : W5Gun
	{
		public override void SetDefaults() => Gun(66, 10, AmmoID.Arrow, 11f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item5, 48, 26);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.typeCount++;
			if (w5.typeCount % 5 == 0) {
				Projectile.NewProjectile(source, position, velocity * 0.8f, ModContent.ProjectileType<FullStop>(), (int)(damage * 2.5f), knockback * 2f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item38 with { Volume = 0.6f }, position);
			}
			else {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<TypeGlyph>(), damage, knockback, player.whoAmI, w5.typeCount % 3);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Arrows fly up out of sight and fall as comets on the cursor.</summary>
	public class CometCaller : W5Gun
	{
		public override void SetDefaults() => Gun(92, 20, AmmoID.Arrow, 10f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item5, 24, 52);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Vector2 from = target + new Vector2(Main.rand.NextFloat(-160f, 160f), -720f);
			Vector2 v = (target - from).SafeNormalize(Vector2.UnitY) * 20f;
			Projectile.NewProjectile(source, from, v, ModContent.ProjectileType<CometShot>(), damage, knockback, player.whoAmI, target.X, target.Y);
			for (int i = 0; i < 5; i++) {
				Dust.NewDustPerfect(position, DustID.YellowStarDust, new Vector2(Main.rand.NextFloat(-1, 1), -6f), 100, default, 1.1f).noGravity = true;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>After a 1 s pause, the next shot is a huge piercing blast.</summary>
	public class Overture : W5Gun
	{
		public override void SetDefaults() => Gun(120, 10, AmmoID.Bullet, 14f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item11, 60, 26);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			bool ready = Main.GameUpdateCount - w5.overtureLastShot >= 60 + Item.useTime;
			w5.overtureLastShot = Main.GameUpdateCount;
			if (ready) {
				Projectile.NewProjectile(source, position, velocity * 1.2f, ModContent.ProjectileType<OvertureBlast>(), damage * 4, knockback * 3f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item92, position);
				return false;
			}
			return true;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0 && Main.GameUpdateCount - player.GetModPlayer<Wave5Player>().overtureLastShot >= 60 + Item.useTime && Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 20f, -4f), DustID.PinkTorch, new Vector2(0, -1f), 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Shotgun; pellets that hit a wall shatter into seeking shards (see Wave5GlobalProjectile).</summary>
	public class SevenYears : W5Gun
	{
		public override void SetDefaults() {
			Gun(110, 32, AmmoID.Bullet, 10f, ItemRarityID.Purple, Item.sellPrice(gold: 25), SoundID.Item36, 56, 24);
			Item.knockBack = 5f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 6; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.22f) * Main.rand.NextFloat(0.85f, 1.15f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class Firstlight : W5Gun
	{
		public override void SetDefaults() => Gun(200, 18, AmmoID.Arrow, 10f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item75, 24, 60);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<FirstlightArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== MAGIC (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class DandelionWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(10, 6, 30, ModContent.ProjectileType<DandelionPuff>(), 5f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item8);

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 4;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Daybloom, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Hold to shine a cone of light that burns enemies. Drains mana while held.</summary>
	public class LumenLamp : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(16, 6, 20, ModContent.ProjectileType<LumenBeam>(), 0f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item13);
			Item.channel = true;
			Item.width = 22;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI, (Main.MouseWorld - player.MountedCenter).ToRotation());
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.Glass, 5).AddIngredient(ItemID.Torch, 10).AddTile(TileID.Anvils).Register();
		}
	}

	public class HourglassOfSand : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(16, 4, 8, ModContent.ProjectileType<SandGrain>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item13);
			Item.width = 22;
			Item.height = 30;
		}

		// Grains that land pile up as sand; right-click turns the hourglass, collapsing the pile into a sandstorm at the cursor.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.GetModPlayer<Wave6WeaponPlayer>().sandPile >= 10;

		public override void HoldItem(Player player) {
			int pile = player.GetModPlayer<Wave6WeaponPlayer>().sandPile;
			if (pile >= 10 && Main.rand.NextFloat() < pile / 120f) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.Sand, 0, -1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			if (player.altFunctionUse == 2) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				W5.Burst(source, target, 70f + w.sandPile * 2f, damage * (2 + w.sandPile / 6), 6f, player.whoAmI, W5Style.Sand, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, target);
				w.sandPile = 0;
				return false;
			}
			for (int i = 0; i < 2; i++) {
				Vector2 from = new Vector2(target.X + Main.rand.NextFloat(-28f, 28f), target.Y - 360f);
				Projectile.NewProjectile(source, from, new Vector2(0, 4f), type, damage, knockback, player.whoAmI, target.Y - 60f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Glass, 10).AddTile(TileID.Anvils).Register();
		}
	}

	public class KindlingTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(26, 8, 20, ModContent.ProjectileType<KindlingBolt>(), 9f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(10).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class BubblePrison : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(40, 12, 28, ModContent.ProjectileType<PrisonBubble>(), 6f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item85);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(12).AddIngredient(ItemID.BottledWater, 3).AddTile(TileID.Anvils).Register();
		}
	}

	public class StasisShard : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(50, 18, 30, ModContent.ProjectileType<StasisZone>(), 1f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item28);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage / 2, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Every bolt is fired again a second later from where you were standing.</summary>
	public class RecallScepter : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(54, 10, 18, ModContent.ProjectileType<RecallBolt>(), 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item43);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.GetModPlayer<Wave5Player>().QueueRecall(type, position, velocity, damage, knockback);
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Inkwell : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(76, 12, 22, ModContent.ProjectileType<InkPot>(), 10f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item1);
			Item.width = 22;
			Item.height = 26;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			velocity.Y -= 3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Bottle).AddTile(TileID.Bookcases).Register();
		}
	}

	public class NovaTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(100, 14, 26, ModContent.ProjectileType<NovaStar>(), 10f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item9);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class GravityWell : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(140, 30, 40, ModContent.ProjectileType<BlackHole>(), 1f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item117);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage / 3, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentNebula, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ShardStorm : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(220, 20, 26, ModContent.ProjectileType<StormShard>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 25), SoundID.Item101);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 center = Main.MouseWorld;
			float spin = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < 8; i++) {
				Vector2 from = center + (spin + MathHelper.TwoPi * i / 8f).ToRotationVector2() * 200f;
				Projectile.NewProjectile(source, from, Vector2.Zero, type, damage, knockback, player.whoAmI, center.X, center.Y);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ExNihilo : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(300, 40, 45, ModContent.ProjectileType<NihilVoid>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item119);

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== SUMMON (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Summon
{
	public abstract class W5MinionStaff : MinionStaff
	{
		protected void Staff(int damage, int buff, int minion, int rare, int value) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = buff;
			Item.shoot = minion;
		}
	}

	public abstract class W5SentryStaff : SentryStaff
	{
		protected void Sentry(int damage, int sentry, int rare, int value) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = SoundID.Item83;
			Item.shoot = sentry;
		}
	}

	public class OwletStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(9, ModContent.BuffType<OwletBuff>(), ModContent.ProjectileType<OwletMinion>(), ItemRarityID.Blue, Item.sellPrice(silver: 40));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.Feather, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class MycelialLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<MycelialLashProjectile>(), 15, 1.5f, 4f, 30);
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class SunObeliskRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(14, ModContent.ProjectileType<SunObelisk>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.SandBlock, 25).AddTile(TileID.Anvils).Register();
		}
	}

	public class EmberBatStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(20, ModContent.BuffType<EmberBatBuff>(), ModContent.ProjectileType<EmberBat>(), ItemRarityID.Orange, Item.sellPrice(gold: 2));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class JellyfishStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(36, ModContent.BuffType<JellyfishBuff>(), ModContent.ProjectileType<JellyfishMinion>(), ItemRarityID.LightRed, Item.sellPrice(gold: 3));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class ChorusLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<ChorusLashProjectile>(), 50, 2f, 4.5f, 28);
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class CryoTotemRod : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(50, ModContent.ProjectileType<CryoTotem>(), ItemRarityID.Pink, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PaperCraneStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(62, ModContent.BuffType<PaperCraneBuff>(), ModContent.ProjectileType<PaperCrane>(), ItemRarityID.Lime, Item.sellPrice(gold: 7));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Book).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class StarlingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(80, ModContent.BuffType<StarlingBuff>(), ModContent.ProjectileType<StarlingMinion>(), ItemRarityID.Yellow, Item.sellPrice(gold: 9));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Fortissimo : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<FortissimoProjectile>(), 150, 3f, 5f, 26);
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 15);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentStardust, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Summons a pair of mirror halves that share one minion slot.</summary>
	public class TwinMirrorStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(180, ModContent.BuffType<TwinMirrorBuff>(), ModContent.ProjectileType<MirrorHalf>(), ItemRarityID.Purple, Item.sellPrice(gold: 25));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI, i).originalDamage = Item.damage;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ProgenitorStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(200, ModContent.BuffType<ProgenitorBuff>(), ModContent.ProjectileType<ProgenitorMinion>(), ItemRarityID.Purple, Item.sellPrice(gold: 30));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
