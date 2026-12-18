using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

// ============================== MELEE ==============================
namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class EmberRapier : ModItem
	{
		public override void SetDefaults() {
			Item.damage = 22;
			Item.knockBack = 3.5f;
			Item.useStyle = ItemUseStyleID.Rapier;
			Item.useAnimation = 11;
			Item.useTime = 11;
			Item.width = 32;
			Item.height = 32;
			Item.UseSound = SoundID.Item1;
			Item.DamageType = DamageClass.MeleeNoSpeed;
			Item.autoReuse = true;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.shoot = ModContent.ProjectileType<EmberRapierProjectile>();
			Item.shootSpeed = 2.3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Swing again right as the previous swing ends to build up to 5 rhythm stacks (+6% damage each).</summary>
	public class RhythmBlade : ModItem
	{
		public const int MaxStacks = 5;
		public const int Window = 12;
		private int stacks;
		private uint lastSwingEnd;

		public override void SetDefaults() {
			Item.width = 46;
			Item.height = 46;
			Item.damage = 26;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 24;
			Item.useAnimation = 24;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 5f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = false; // timing your clicks is the whole point
			Item.useTurn = true;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) {
				return null;
			}
			uint now = Main.GameUpdateCount;
			long gap = (long)now - lastSwingEnd;
			if (lastSwingEnd != 0 && gap >= 0 && gap <= Window) {
				if (stacks < MaxStacks) {
					stacks++;
					SoundEngine.PlaySound(SoundID.Item26 with { Volume = 0.4f, Pitch = -0.3f + stacks * 0.15f }, player.Center);
					CombatText.NewText(player.getRect(), new Color(255, 200, 120), new string('♪', stacks));
				}
			}
			else {
				stacks = 0;
			}
			lastSwingEnd = now + (uint)player.itemAnimationMax;
			return null;
		}

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			damage += 0.06f * stacks;
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (stacks > 0 && Main.rand.NextBool(4 - System.Math.Min(3, stacks / 2))) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Torch, 0, 0, 100, default, 1f + stacks * 0.15f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(10).AddIngredient(ItemID.Bone, 20).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Chills on hit; hitting an already chilled enemy shatters the chill for 50% bonus damage and shards.</summary>
	public class Rimecleaver : ModItem
	{
		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 56;
			Item.damage = 66;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.scale = 1.15f;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			if (target.HasBuff<Chilled>()) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			int chilled = ModContent.BuffType<Chilled>();
			if (target.HasBuff(chilled)) {
				target.RequestBuffRemoval(chilled);
				SoundEngine.PlaySound(SoundID.Item27, target.Center);
				if (player.whoAmI == Main.myPlayer) {
					for (int i = 0; i < 4; i++) {
						Vector2 vel = new Vector2(Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-6f, -2f));
						Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Center, vel, ModContent.ProjectileType<FriendlyIceShard>(),
							(int)(hit.SourceDamage * 0.25f), 0f, player.whoAmI);
						p.DamageType = DamageClass.Melee;
					}
				}
			}
			else {
				target.AddBuff(chilled, 180);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.IceTorch, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class Starsplitter : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 60;
			Item.damage = 115;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<FriendlyFallingStar>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				FriendlyFallingStar.CallOn(source, Main.MouseWorld + new Vector2(Main.rand.NextFloat(-60f, 60f), 0f), (int)(damage * 0.5f), player.whoAmI, DamageClass.Melee);
			}
			// Every fourth swing calls a star down on every enemy near the cursor (up to eight).
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.starSwings % 4 == 0) {
				int called = 0;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Main.MouseWorld) < 400f && called++ < 8) {
						FriendlyFallingStar.CallOn(source, npc.Center, (int)(damage * 0.6f), player.whoAmI, DamageClass.Melee);
					}
				}
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Coda: every swing releases a fan of five notes.</summary>
	public class Coda : ModItem
	{
		public override void SetDefaults() {
			Item.width = 64;
			Item.height = 64;
			Item.damage = 210;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<SonicNote>();
			Item.shootSpeed = 13f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Four swings without a break build to the finale: nine piercing notes.
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.codaChain++;
			w.codaTime = Item.useAnimation + 20;
			bool finale = w.codaChain % 4 == 0;
			int half = finale ? 4 : 2;
			for (int i = -half; i <= half; i++) {
				Projectile p = Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(i * (finale ? 0.09f : 0.12f)), type, (int)(damage * 0.4f), knockback * 0.5f, player.whoAmI);
				p.DamageType = DamageClass.Melee;
				if (finale) {
					p.penetrate = 3;
				}
			}
			if (finale) {
				SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f }, position);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentSolar, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== RANGED ==============================
namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class BrambleBlowpipe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 38;
			Item.height = 12;
			Item.damage = 14;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item63;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Seed;
			Item.useAmmo = AmmoID.Dart;
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<BrambleDart>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient<GlowcapFiber>(8).AddTile(TileID.Anvils).Register();
		}
	}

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

	public class HailstormRepeater : ModItem
	{
		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 50;
			Item.damage = 50;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 17;
			Item.useAnimation = 17;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2.5f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item5;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.useAmmo = AmmoID.Arrow;
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<HailArrow>();
		}

		/// <summary>Every sixth arrow also calls a column of hail down on the cursor.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.hailShots % 6 == 0) {
				Vector2 at = Main.MouseWorld;
				for (int i = 0; i < 6; i++) {
					Vector2 from = at + new Vector2(Main.rand.NextFloat(-50f, 50f), -520f - i * 40f);
					Projectile s = Projectile.NewProjectileDirect(source, from, new Vector2(0, 14f), ModContent.ProjectileType<FriendlyIceShard>(), damage / 2, 1f, player.whoAmI);
					s.DamageType = DamageClass.Ranged;
				}
				SoundEngine.PlaySound(SoundID.Item120 with { Volume = 0.5f }, at);
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class AstrolabeRifle : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 22;
			Item.damage = 92;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item40;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 12f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<AstrolabeShot>();
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Fires faster the longer you hold it (up to 4x), and winds down when you stop.</summary>
	public class Metronome : ModItem
	{
		private float tempo; // 0..3

		public override void SetDefaults() {
			Item.width = 56;
			Item.height = 24;
			Item.damage = 70;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 14f;
		}

		public override float UseSpeedMultiplier(Player player) => 1f + tempo;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			tempo = System.Math.Min(3f, tempo + 0.2f);
			return true;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0) {
				tempo = System.Math.Max(0f, tempo - 0.05f);
			}
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(4);

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentVortex, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== MAGIC ==============================
namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class FireflyJar : ModItem
	{
		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 26;
			Item.damage = 8;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 6;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<Firefly>();
			Item.shootSpeed = 4f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.8f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(6).AddIngredient(ItemID.Firefly, 3).AddIngredient(ItemID.Bottle).AddTile(TileID.WorkBenches).Register();
		}
	}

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

	public class ShatterglassWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 34;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 9;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item28;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<IceCrystalBolt>();
			Item.shootSpeed = 13f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class OrreryStaff : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 78;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 16;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item105;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<OrreryPlanet>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 centre = Main.MouseWorld;
			Projectile.NewProjectile(source, centre, Vector2.Zero, type, damage, knockback, player.whoAmI, centre.X, centre.Y);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Five notes, spaced like a musical staff, that converge on the cursor.</summary>
	public class Requiem : ModItem
	{
		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 34;
			Item.damage = 135;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 15;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item26;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<RequiemNote>();
			Item.shootSpeed = 14f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 cursor = Main.MouseWorld;
			Vector2 perp = velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
			for (int i = -2; i <= 2; i++) {
				Vector2 start = position + perp * i * 22f;
				Vector2 vel = (cursor - start).SafeNormalize(Vector2.UnitX) * velocity.Length();
				Projectile.NewProjectile(source, start, vel, type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentNebula, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}

// ============================== SUMMON ==============================
namespace NotOriginal.Content.Items.Weapons.Summon
{
	public abstract class MinionStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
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
	}

	public class LanternMothStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 10;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<LanternMothBuff>();
			Item.shoot = ModContent.ProjectileType<LanternMoth>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(8).AddIngredient(ItemID.Torch, 10).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Anvils).Register();
		}
	}

	public class FrostlingStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 38;
			Item.height = 38;
			Item.damage = 46;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<FrostlingBuff>();
			Item.shoot = ModContent.ProjectileType<Frostling>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public abstract class SentryStaff : ModItem
	{
		protected virtual bool PlaceInAir => false;

		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 spot;
			if (PlaceInAir) {
				spot = Main.MouseWorld;
				player.LimitPointToPlayerReachableArea(ref spot);
			}
			else {
				player.FindSentryRestingSpot(type, out int worldX, out int worldY, out int _);
				spot = new Vector2(worldX, worldY - ContentSamples.ProjectilesByType[type].height / 2);
			}
			Projectile.NewProjectileDirect(source, spot, Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			player.UpdateMaxTurrets();
			return false;
		}
	}

	public class CinderChimeRod : SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 22;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<CinderChime>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class GrandPendulumStaff : SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 160;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 20;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 8f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item113;
			Item.shoot = ModContent.ProjectileType<GrandPendulum>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentStardust, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class StarlaceWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<StarlaceWhipProjectile>(), 95, 3f, 5f, 28);
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
