using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

// ============================== MELEE (7) ==============================
namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Every other swing throws a returning sickle.</summary>
	public class SicklePair : ModItem
	{
		private bool throwNext;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 15;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 3.5f;
			Item.value = Item.sellPrice(silver: 50);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ThrownSickle>();
			Item.shootSpeed = 10f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			throwNext = !throwNext;
			if (!throwNext) {
				return false;
			}
			// Every third throw, with both sickles in hand, sends them out together in a crossing X.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.sickleThrows % 3 == 0 && player.ownedProjectileCounts[type] == 0) {
				for (int k = -1; k <= 1; k += 2) {
					Projectile.NewProjectile(source, position, velocity.RotatedBy(k * 0.35f), type, (int)(damage * 1.2f), knockback, player.whoAmI);
				}
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.5f }, player.Center);
				return false;
			}
			return player.ownedProjectileCounts[type] < 2;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	public class MirageKhopesh : ModItem
	{
		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 21;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 4.5f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SandCrescent>();
			Item.shootSpeed = 10f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.7f);
		}

		/// <summary>Swinging while moving fast leaves a row of three crescents along your path instead of one.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (Math.Abs(player.velocity.X) < 6f) {
				return true;
			}
			for (int k = 0; k < 3; k++) {
				Vector2 at = position - player.velocity * (k * 5f);
				Projectile.NewProjectile(source, at, velocity, type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class PrismLance : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.SkipsInitialUseSound[Type] = true;
			ItemID.Sets.Spears[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 48;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 22;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.damage = 44;
			Item.knockBack = 5f;
			Item.noUseGraphic = true;
			Item.DamageType = DamageClass.Melee;
			Item.noMelee = true;
			Item.shootSpeed = 4f;
			Item.shoot = ModContent.ProjectileType<PrismLanceProjectile>();
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		/// <summary>Every fourth thrust also fires a long prism ray along the thrust.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.lanceThrusts % 4 == 0) {
				Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
				W5.Beam(source, player.Center + dir * 40f, player.Center + dir * 520f, damage, player.whoAmI, W5Style.Light, DamageClass.Melee, 16);
				SoundEngine.PlaySound(SoundID.Item72 with { Volume = 0.6f }, player.Center);
			}
			return true;
		}

		public override bool? UseItem(Player player) {
			if (!Main.dedServ && Item.UseSound.HasValue) {
				SoundEngine.PlaySound(Item.UseSound.Value, player.Center);
			}
			return null;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class ReverberatingChakram : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 30;
			Item.damage = 58;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ReverbChakram>();
			Item.shootSpeed = 16f;
		}

		// Right-click while the chakram is out to make it reverberate: a ring of sound bursts from it (once per throw).
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == Item.shoot && p.owner == player.whoAmI && p.ai[2] == 0) {
						return true;
					}
				}
				return false;
			}
			return player.ownedProjectileCounts[Item.shoot] < 1;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[2] == 0) {
					p.ai[2] = 1;
					p.netUpdate = true;
					W5.Burst(source, p.Center, 130f, (int)(damage * 1.5f), 4f, player.whoAmI, W5Style.Music, DamageClass.Melee);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f }, p.Center);
				}
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.HallowedBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Overgrowth : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 56;
			Item.damage = 82;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer || player.ownedProjectileCounts[ModContent.ProjectileType<VineEruption>()] >= 3) {
				return;
			}
			if (WorldHelper.TryFindGround(target.Center.X, target.Bottom.Y, out float groundY)) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), new Vector2(target.Center.X, groundY - 56f), Vector2.Zero,
					ModContent.ProjectileType<VineEruption>(), (int)(hit.SourceDamage * 0.6f), 6f, player.whoAmI);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Hits write chapters; at five, the next swing releases a giant wave.</summary>
	public class Epilogue : ModItem
	{
		public override void SetDefaults() {
			Item.width = 70;
			Item.height = 70;
			Item.damage = 240;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.25f;
			Item.shoot = ModContent.ProjectileType<EpilogueWave>();
			Item.shootSpeed = 14f;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			var state = player.GetModPlayer<WeaponStatePlayer>();
			if (state.epilogueChapters < 5) {
				state.epilogueChapters++;
				CombatText.NewText(player.getRect(), new Color(255, 240, 210), state.epilogueChapters.ToString(), false, true);
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			var state = player.GetModPlayer<WeaponStatePlayer>();
			if (state.epilogueChapters < 5) {
				return false;
			}
			state.epilogueChapters = 0;
			SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.4f }, player.Center);
			Projectile.NewProjectile(source, position, velocity, type, damage * 3, knockback * 2f, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentSolar, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Each swing fires the signature projectile of a random earlier sword in the mod.</summary>
	public class TheFirstBlade : ModItem
	{
		public override void SetDefaults() {
			Item.width = 72;
			Item.height = 72;
			Item.damage = 330;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 16;
			Item.useAnimation = 16;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 7f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.3f;
			Item.shoot = ModContent.ProjectileType<ThornSeed>();
			Item.shootSpeed = 12f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int part = (int)(damage * 0.5f);
			switch (Main.rand.Next(5)) {
				case 0:
					for (int i = -1; i <= 1; i++) {
						SpawnMelee(source, player, position, velocity.RotatedBy(i * 0.15f) * 0.8f, ModContent.ProjectileType<ThornSeed>(), part, knockback);
					}
					break;
				case 1:
					SpawnMelee(source, player, position, velocity, ModContent.ProjectileType<WaterWave>(), part, knockback);
					break;
				case 2:
					SpawnMelee(source, player, position, velocity * 1.2f, ModContent.ProjectileType<MirrorbreakerBlade>(), part, knockback);
					break;
				case 3:
					for (int i = -2; i <= 2; i++) {
						SpawnMelee(source, player, position, velocity.RotatedBy(i * 0.12f), ModContent.ProjectileType<SonicNote>(), part / 2, knockback);
					}
					break;
				default:
					for (int i = 0; i < 3; i++) {
						FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), part, player.whoAmI, DamageClass.Melee);
					}
					break;
			}
			return false;
		}

		private static void SpawnMelee(IEntitySource source, Player player, Vector2 pos, Vector2 vel, int type, int damage, float kb) {
			Projectile p = Projectile.NewProjectileDirect(source, pos, vel, type, damage, kb, player.whoAmI);
			p.DamageType = DamageClass.Melee;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}

// ============================== RANGED (7) ==============================
namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SapFlinger : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.damage = 10;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = false;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SapGlob>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Gel, 15).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class MirageLongbow : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 48;
			Item.damage = 17;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 9f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<MirageArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class SpectrumRepeater : ModItem
	{
		private int colour;

		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 24;
			Item.damage = 30;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 9;
			Item.useAnimation = 9;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 11f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<SpectrumBullet>(), damage, knockback, player.whoAmI, colour);
			// (All three colours on one enemy within 2 s cause a white burst: see SpectrumBullet.)
			colour = (colour + 1) % 3;
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class ThunderheadLauncher : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 26;
			Item.damage = 40;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 40;
			Item.useAnimation = 40;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item61;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<StormCloud>();
			Item.shootSpeed = 12f;
		}

		// Right-click conducts the storm: every cloud you have out strikes the enemy nearest the cursor at once, then dissipates.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse == 2 ? player.ownedProjectileCounts[Item.shoot] > 0 : player.ownedProjectileCounts[Item.shoot] < 2;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				NPC n = Common.Utilities.TargetingHelper.ClosestTarget(Main.MouseWorld, 500f);
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI) {
						if (n != null) {
							W5.Beam(source, p.Center, n.Center, damage * 3, player.whoAmI, W5Style.Electric, DamageClass.Ranged, 16);
						}
						p.Kill();
					}
				}
				SoundEngine.PlaySound(SoundID.Thunder with { Volume = 0.6f }, Main.MouseWorld);
				return false;
			}
			Vector2 target = Main.MouseWorld + new Vector2(0, -180f);
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, target.X, target.Y);
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(10).AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.HallowedBar, 8)
				.AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SpiralShot : ModItem
	{
		public override void SetDefaults() {
			Item.width = 52;
			Item.height = 24;
			Item.damage = 54;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 14;
			Item.useAnimation = 14;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item41;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 12f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Firing without pause widens the helix (three steps); a wider helix hits 15% harder per step.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.spiralWiden = Math.Min(3, w.spiralWiden + 1);
			w.spiralIdle = Item.useTime + 12;
			float width = 1f + (w.spiralWiden - 1) * 0.6f;
			int dmg = (int)(damage * (1f + (w.spiralWiden - 1) * 0.15f));
			for (int side = -1; side <= 1; side += 2) {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HelixBullet>(), dmg, knockback, player.whoAmI, side, width);
			}
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Consecutive hits build up to +50% damage; a bullet that misses resets the build-up.</summary>
	public class Crescendo : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 26;
			Item.damage = 64;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 6;
			Item.useAnimation = 6;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 14f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<CrescendoBullet>();
			velocity = velocity.RotatedByRandom(0.05f);
		}

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			damage += 0.05f * player.GetModPlayer<WeaponStatePlayer>().crescendoStacks;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(3);

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentVortex, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Every shot fires a random earlier arrow from the mod.</summary>
	public class PrimordialBow : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 60;
			Item.damage = 190;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 12;
			Item.useAnimation = 12;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 15f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			int[] arrows = {
				ModContent.ProjectileType<SplinterArrow>(), ModContent.ProjectileType<SonicArrow>(), ModContent.ProjectileType<HailArrow>(),
				ModContent.ProjectileType<InkQuill>(), ModContent.ProjectileType<EchoArrow>(), ModContent.ProjectileType<MirageArrow>(),
			};
			type = arrows[Main.rand.Next(arrows.Length)];
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}

// ============================== MAGIC (8) ==============================
namespace NotOriginal.Content.Items.Weapons.Magic
{
	public abstract class SimpleMagicWeapon : ModItem
	{
		protected void Defaults(int damage, int mana, int useTime, int shoot, float speed, int rare, int value, Terraria.Audio.SoundStyle sound, bool staff = true) {
			Item.width = 36;
			Item.height = 36;
			Item.damage = damage;
			Item.DamageType = DamageClass.Magic;
			Item.mana = mana;
			Item.useTime = useTime;
			Item.useAnimation = useTime;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = value;
			Item.rare = rare;
			Item.UseSound = sound;
			Item.autoReuse = true;
			Item.shoot = shoot;
			Item.shootSpeed = speed;
		}
	}

	public class MorningDewWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(9, 4, 18, ModContent.ProjectileType<DewDrop>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item21);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient(ItemID.Daybloom, 2).AddIngredient(ItemID.BottledWater).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class DuneTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(15, 14, 30, ModContent.ProjectileType<SandTornado>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item34);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 2;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 480f) {
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 480f;
			}
			Projectile.NewProjectile(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class RefractionStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(38, 10, 20, ModContent.ProjectileType<RefractionBeam>(), 8f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item72);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class SoulLantern : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(34, 20, 30, ModContent.ProjectileType<SoulLanternProj>(), 1f, ItemRarityID.LightRed, Item.sellPrice(gold: 2), SoundID.Item8);
			Item.width = 22;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.SoulofLight, 8).AddIngredient<SirenScale>(4).AddTile(TileID.Anvils).Register();
		}
	}

	public class ChainCodex : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(52, 12, 22, ModContent.ProjectileType<ChainBolt>(), 12f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item93);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.SpellTome).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.Bookcases).Register();
		}
	}

	public class BloomSceptre : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(64, 14, 24, ModContent.ProjectileType<BloomBud>(), 1f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item8);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Casting on one of your buds feeds it instead (up to twice): four more petals each time.
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && Vector2.Distance(p.Center, Main.MouseWorld) < 50f && p.ModProjectile is BloomBud bud && bud.Feed()) {
					return false;
				}
			}
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Aria : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(150, 12, 16, ModContent.ProjectileType<AriaNote>(), 13f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item26);
			Item.width = 30;
			Item.height = 34;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentNebula, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Casts a random earlier spell from the mod.</summary>
	public class CodexOfFirsts : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(240, 18, 18, ModContent.ProjectileType<ResonantBolt>(), 12f, ItemRarityID.Purple, Item.sellPrice(gold: 30), SoundID.Item117);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 dir = velocity.SafeNormalize(Vector2.UnitX);
			(int t, float speed) = Main.rand.Next(6) switch {
				0 => (ModContent.ProjectileType<ResonantBolt>(), 11f),
				1 => (ModContent.ProjectileType<ParadoxOrb>(), 13f),
				2 => (ModContent.ProjectileType<HymnBubble>(), 7f),
				3 => (ModContent.ProjectileType<IceCrystalBolt>(), 14f),
				4 => (ModContent.ProjectileType<ChainBolt>(), 12f),
				_ => (ModContent.ProjectileType<RefractionBeam>(), 8f),
			};
			Projectile.NewProjectile(source, position, dir * speed, t, damage, knockback, player.whoAmI);
			return false;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);
	}
}

// ============================== SUMMON (8) ==============================
namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class PineconeSentryStaff : SentryStaff
	{
		public override void SetDefaults() {
			Item.width = 32;
			Item.height = 32;
			Item.damage = 9;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<PineSentry>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(10).AddIngredient(ItemID.Acorn, 5).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class ScarabStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 13;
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
			Item.buffType = ModContent.BuffType<ScarabBuff>();
			Item.shoot = ModContent.ProjectileType<ScarabMinion>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class PrismWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<PrismWhipProjectile>(), 36, 2f, 4.5f, 30);
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class GyroDroneStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 40;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<GyroDroneBuff>();
			Item.shoot = ModContent.ProjectileType<GyroDrone>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(10).AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MandrakeStaff : SentryStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 70;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 15;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 7);
			Item.rare = ItemRarityID.Lime;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<MandrakeSentry>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 10).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SunfireWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<SunfireWhipProjectile>(), 110, 3f, 5f, 28);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 9);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BeetleHusk, 6).AddIngredient(ItemID.LihzahrdPowerCell).AddIngredient<StarlitPlume>(8).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class EchoLegionStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 110;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<EchoKnightBuff>();
			Item.shoot = ModContent.ProjectileType<EchoKnight>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentStardust, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class FirstSummoning : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 170;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<OriginMinionBuff>();
			Item.shoot = ModContent.ProjectileType<OriginMinion>();
		}
	}
}
