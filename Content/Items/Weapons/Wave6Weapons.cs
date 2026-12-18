using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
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

	/// <summary>Per-player state for the wave 6 weapons (combo counters, meters, parry windows).</summary>
	public class Wave6WeaponPlayer : ModPlayer
	{
		// Riposte
		public int parryWindow;
		public int parryCooldown;
		public bool riposteReady;
		// Clawpick, Meridian, Apotheosis, Echo Knight's Blade
		public int clawCombo;
		public Vector2 meridianLast;
		public bool meridianLastHorizontal;
		public int meridianLastTime;
		public int ascension;
		public int ascensionDecay;
		public int echoCombo;
		public int echoComboTime;
		// Petalstorm
		public const int BloomMax = 20;
		public int petalBloom;
		// Umbra Edge, Last Rites
		public bool umbraDark;
		public int riteCount;
		// Duelist's Longbow
		public int duelFocus;
		// Escapement
		public int overwind;
		// Corona Rifle
		public float coronaHeat;
		public int coronaLock;
		// Bloomheart Staff, Duskflare Tome
		public const int OvergrowthMax = 50;
		public int overgrowth;
		public bool duskNext;
		// Squire's Banner: your own hits rally the squires
		public int squireRallyTarget;
		public int squireRallyTime;
		// Drone Remote: the marked enemy
		public int droneMark;
		public int droneMarkTime;
		// Wave 5 deepening (rework batch 3)
		public int riptideCount;
		public Vector2 cometLast;
		public int cometTime;
		public int cometChain;
		public int sandPile;
		public int kaleidoVolley;
		public const int SandPileMax = 60;
		// Wave 4 deepening (rework batch 4)
		public int sickleThrows;
		public int lanceThrusts;
		public int spiralWiden;
		public int spiralIdle;
		// Waves 1-3 deepening (rework batch 5)
		public int barkShots;
		public int shroomShots;
		public int tideSwings;
		public int starSwings;
		public int codaChain;
		public int codaTime;
		public int hailShots;
		// Old fields kept so nothing else breaks
		public int bowCount;
		public int geodeCount;

		public const int AscensionMax = 30;
		public const int DuelFocusTime = 60;

		public void AddAscension(int amount) {
			ascension = Math.Min(AscensionMax, ascension + amount);
			ascensionDecay = 180;
		}

		private void Rally(NPC target) {
			if (Player.ownedProjectileCounts[ModContent.ProjectileType<SquireMinion>()] > 0) {
				squireRallyTarget = target.whoAmI;
				squireRallyTime = 90;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			Rally(target);
			FeedLantern(target);
		}

		/// <summary>Soul Lantern: an enemy you kill while a lantern circles you feeds it a second (up to 10 s) and a burst of soul bolts.</summary>
		private void FeedLantern(NPC target) {
			if (target.life > 0 || target.lifeMax <= 5 || target.friendly || Player.whoAmI != Main.myPlayer) {
				return;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == Player.whoAmI && p.type == ModContent.ProjectileType<SoulLanternProj>()) {
					p.timeLeft = Math.Min(600, p.timeLeft + 60);
					p.netUpdate = true;
					for (int i = 0; i < 3; i++) {
						Projectile.NewProjectile(p.GetSource_FromThis(), p.Center, (target.Center - p.Center).SafeNormalize(Vector2.UnitX).RotatedBy((i - 1) * 0.3f) * 10f,
							ModContent.ProjectileType<SoulBolt>(), p.damage, 1f, Player.whoAmI);
					}
					break;
				}
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.type != ModContent.ProjectileType<SoulBolt>()) {
				FeedLantern(target);
			}
			if (!proj.minion && !proj.sentry && !ProjectileID.Sets.MinionShot[proj.type] && !ProjectileID.Sets.SentryShot[proj.type] && proj.DamageType != DamageClass.Summon
				|| ProjectileID.Sets.IsAWhip[proj.type]) {
				Rally(target);
			}
		}

		public override void PostUpdate() {
			if (squireRallyTime > 0) {
				squireRallyTime--;
			}
			if (cometTime > 0 && --cometTime == 0) {
				cometChain = 0;
			}
			if (spiralIdle > 0 && --spiralIdle == 0) {
				spiralWiden = 0;
			}
			if (codaTime > 0 && --codaTime == 0) {
				codaChain = 0;
			}
			if (droneMarkTime > 0) {
				droneMarkTime--;
			}
			if (parryWindow > 0) {
				parryWindow--;
			}
			if (parryCooldown > 0) {
				parryCooldown--;
			}
			if (meridianLastTime > 0) {
				meridianLastTime--;
			}
			if (echoComboTime > 0 && --echoComboTime == 0) {
				echoCombo = 0;
			}
			if (ascensionDecay > 0) {
				ascensionDecay--;
			}
			else if (ascension > 0 && Main.GameUpdateCount % 10 == 0) {
				ascension--;
			}
			if (coronaLock > 0) {
				coronaLock--;
			}
			else if (coronaHeat > 0f && Player.itemAnimation == 0) {
				coronaHeat = Math.Max(0f, coronaHeat - 0.8f);
			}
			// Duelist's focus: builds while standing still with the bow out.
			bool holdingDuelist = Player.HeldItem.type == ModContent.ItemType<Ranged.DuelistsLongbow>();
			if (holdingDuelist && Player.velocity.LengthSquared() < 0.05f) {
				if (duelFocus < DuelFocusTime && ++duelFocus == DuelFocusTime) {
					SoundEngine.PlaySound(SoundID.MaxMana, Player.Center);
				}
			}
			else {
				duelFocus = 0;
			}
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			if (parryWindow <= 0) {
				return false;
			}
			// A clean parry: no damage, a short invulnerability, and the next Riposte hit becomes a counter.
			parryWindow = 0;
			parryCooldown = 0;
			riposteReady = true;
			Player.SetImmuneTimeForAllTypes(40);
			SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.4f }, Player.Center);
			for (int i = 0; i < 16; i++) {
				Dust.NewDustPerfect(Player.Center, DustID.Silver, Main.rand.NextVector2CircularEdge(5f, 5f), 100, default, 1.3f).noGravity = true;
			}
			if (Player.whoAmI == Main.myPlayer && Player.HeldItem.ModItem is Melee.Riposte) {
				Vector2 at = Player.Center + new Vector2(Player.direction * 50f, 0);
				NPC near = TargetingHelper.ClosestTarget(Player.Center, 160f);
				if (near != null) {
					at = near.Center;
				}
				Projectile.NewProjectile(Player.GetSource_ItemUse(Player.HeldItem), at, Vector2.Zero, ModContent.ProjectileType<RiposteSlash>(),
					Player.GetWeaponDamage(Player.HeldItem) * 2, 6f, Player.whoAmI);
			}
			return true;
		}
	}
}

// ============================== MELEE (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Combo: swings 1 and 2 fling ricocheting pebbles, swing 3 hurls a rolling boulder.</summary>
	public class Clawpick : W5Sword
	{
		public override void SetDefaults() {
			Sword(17, 22, 4f, ItemRarityID.Blue, Item.sellPrice(silver: 60), 40);
			Item.pick = 59;
			Item.useTurn = true;
			Item.shoot = ModContent.ProjectileType<ClawPebble>();
			Item.shootSpeed = 7f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.clawCombo = (w.clawCombo + 1) % 3;
			if (w.clawCombo == 0) {
				Projectile.NewProjectile(source, position, new Vector2(Math.Sign(velocity.X == 0 ? player.direction : velocity.X) * 6f, -2f),
					ModContent.ProjectileType<ClawBoulder>(), damage, knockback * 2f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.6f }, position);
				return false;
			}
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.3f) + new Vector2(0, -2f), type, damage / 2, 1f, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Swings stoke up to three wisps that circle you. Right-click flings them at your enemies.</summary>
	public class Wickblade : W5Sword
	{
		public override void SetDefaults() {
			Sword(25, 22, 4f, ItemRarityID.Green, Item.sellPrice(gold: 1), 44);
			Item.shoot = ModContent.ProjectileType<WickWisp>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			Item.useStyle = player.altFunctionUse == 2 ? ItemUseStyleID.HoldUp : ItemUseStyleID.Swing;
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			List<Projectile> orbiting = new();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[1] == 0) {
					orbiting.Add(p);
				}
			}
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in orbiting) {
					p.ai[1] = 1;
					p.velocity = (Main.MouseWorld - p.Center).SafeNormalize(Vector2.UnitX) * 12f;
					p.netUpdate = true;
				}
				if (orbiting.Count > 0) {
					SoundEngine.PlaySound(SoundID.Item20, player.Center);
				}
				return false;
			}
			if (orbiting.Count < 3) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, (int)(damage * 0.8f), 1f, player.whoAmI, 0, 0, orbiting.Count);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Hits send mossy shockwaves both ways that raise thorns. Swing while falling fast for a slam: bigger waves and thorns.</summary>
	public class Mossmaul : W5Sword
	{
		public override void SetDefaults() {
			Sword(34, 32, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 52);
			Item.hammer = 70;
		}

		public override void UseItemFrame(Player player) {
			if (player.whoAmI == Main.myPlayer && player.velocity.Y > 6f && player.itemAnimation == player.itemAnimationMax - 1) {
				player.velocity.Y = 14f; // commit to the slam
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			bool slam = player.velocity.Y > 6f;
			for (int s = -1; s <= 1; s += 2) {
				Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Bottom + new Vector2(s * 20, -20), new Vector2(s * (slam ? 11f : 8f), 0),
					ModContent.ProjectileType<MossWave>(), damageDone / 2 + 1, 2f, player.whoAmI, HColor.Leaf, slam ? 1.6f : 1f);
				p.DamageType = DamageClass.Melee;
				if (slam) {
					p.timeLeft = 70;
				}
			}
			if (slam) {
				SoundEngine.PlaySound(SoundID.Item14, target.Center);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>
	/// Right-click to parry: for a third of a second, a hit is negated entirely and answered with a crossing counter-slash,
	/// and your next blade hit ripostes for triple damage.
	/// </summary>
	public class Riposte : W5Sword
	{
		public override void SetDefaults() => Sword(48, 14, 3f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 40);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (player.altFunctionUse == 2) {
				if (w.parryCooldown > 0) {
					return false;
				}
				Item.useStyle = ItemUseStyleID.Thrust;
				Item.noMelee = true;
				return true;
			}
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = false;
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2 && player.ItemAnimationJustStarted) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				w.parryWindow = 20;
				w.parryCooldown = 60;
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.6f }, player.Center);
			}
			return null;
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.riposteReady) {
				w.riposteReady = false;
				modifiers.SourceDamage *= 3f;
				modifiers.SetCrit();
				SoundEngine.PlaySound(SoundID.Item37, target.Center);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().riposteReady) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.Silver, 0, 0, 100, default, 1.3f).noGravity = true;
			}
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.parryWindow > 0 && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 16f, Main.rand.NextFloat(-14f, 14f)), DustID.Silver, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Up to two gears at once. Gears that pass close to each other arc sparks between them.
	/// Right-click detonates every gear you have out into a spray of cog shrapnel.
	/// </summary>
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

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.ownedProjectileCounts[Item.shoot] > 0;
			}
			return player.ownedProjectileCounts[Item.shoot] < 2;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					for (int i = 0; i < 6; i++) {
						Projectile.NewProjectile(source, p.Center, (i * MathHelper.TwoPi / 6 + Main.rand.NextFloat(0.3f)).ToRotationVector2() * 9f,
							ModContent.ProjectileType<CogShrapnel>(), damage / 2, 2f, player.whoAmI);
					}
					W5.Burst(source, p.Center, 70f, damage, 4f, player.whoAmI, W5Style.Brass, DamageClass.Melee);
					p.Kill();
				}
			}
			SoundEngine.PlaySound(SoundID.Item14, player.Center);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings scatter spiralling petals; each petal hit adds bloom. At full bloom, the next swing releases a petal vortex.</summary>
	public class Petalstorm : W5Sword
	{
		public override void SetDefaults() {
			Sword(82, 20, 5f, ItemRarityID.Lime, Item.sellPrice(gold: 7), 50);
			Item.shoot = ModContent.ProjectileType<StormPetal>();
			Item.shootSpeed = 9f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.petalBloom >= Wave6WeaponPlayer.BloomMax) {
				w.petalBloom = 0;
				Projectile.NewProjectile(source, position, velocity * 0.6f, ModContent.ProjectileType<PetalVortex>(), damage / 2, 0f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item105, position);
				return false;
			}
			for (int i = 0; i < 5; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy((i - 2) * 0.25f), type, (int)(damage * 0.35f), 1f, player.whoAmI, i % 2 == 0 ? 1 : -1);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().petalBloom >= Wave6WeaponPlayer.BloomMax && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0, -1f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings summon spectral khopeshes that circle you (up to three). Right-click hurls them all at the cursor.</summary>
	public class KhopeshOfKings : W5Sword
	{
		public override void SetDefaults() {
			Sword(115, 22, 5f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), 48);
			Item.shoot = ModContent.ProjectileType<RoyalKhopesh>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			Item.useStyle = player.altFunctionUse == 2 ? ItemUseStyleID.Shoot : ItemUseStyleID.Swing;
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int orbiting = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[1] == 0) {
					orbiting++;
					if (player.altFunctionUse == 2) {
						p.ai[1] = 1;
						p.velocity = (Main.MouseWorld - p.Center).SafeNormalize(Vector2.UnitX) * 20f;
						p.netUpdate = true;
					}
				}
			}
			if (player.altFunctionUse == 2) {
				if (orbiting > 0) {
					SoundEngine.PlaySound(SoundID.Item71, player.Center);
				}
				return false;
			}
			if (orbiting < 3) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, (int)(damage * 0.7f), knockback, player.whoAmI, orbiting * MathHelper.TwoPi / 3f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings alternate a slow sun disc and a fast crescent moon. When a moon catches a sun, they merge into an eclipse.</summary>
	public class UmbraEdge : W5Sword
	{
		public override void SetDefaults() {
			Sword(160, 16, 5f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), 58);
			Item.shoot = ModContent.ProjectileType<UmbraSun>();
			Item.shootSpeed = 10f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.umbraDark = !w.umbraDark;
			int t = w.umbraDark ? ModContent.ProjectileType<UmbraMoon>() : type;
			Projectile.NewProjectile(source, position, velocity * (w.umbraDark ? 1.5f : 0.8f), t, (int)(damage * 0.75f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Swings draw a line of starlight through the cursor, alternating across and down. Where two lines cross, a star node bursts.</summary>
	public class Meridian : W5Sword
	{
		public override void SetDefaults() {
			Sword(185, 20, 6f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			Vector2 at = Main.MouseWorld;
			bool horizontal = !w.meridianLastHorizontal;
			Vector2 half = horizontal ? new Vector2(420f, 0) : new Vector2(0, 420f);
			W5.Beam(source, at - half, at + half, (int)(damage * 0.8f), player.whoAmI, W5Style.Star, DamageClass.Melee, 14);
			if (w.meridianLastTime > 0) {
				// The last line was the other orientation: find where the two lines cross.
				Vector2 cross = horizontal ? new Vector2(w.meridianLast.X, at.Y) : new Vector2(at.X, w.meridianLast.Y);
				if (Math.Abs(cross.X - at.X) <= 420f && Math.Abs(cross.Y - at.Y) <= 420f
					&& Math.Abs(cross.X - w.meridianLast.X) <= 420f && Math.Abs(cross.Y - w.meridianLast.Y) <= 420f) {
					Projectile.NewProjectile(source, cross, Vector2.Zero, ModContent.ProjectileType<StarNode>(), (int)(damage * 0.5f), 0f, player.whoAmI);
				}
			}
			w.meridianLast = at;
			w.meridianLastHorizontal = horizontal;
			w.meridianLastTime = 90;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>
	/// Swings call three holy spears down on the cursor. Spear hits build Ascension.
	/// At full Ascension, right-click to call Judgment: a ring of twelve spears that converge on the cursor.
	/// </summary>
	public class Apotheosis : W5Sword
	{
		public override void SetDefaults() {
			Sword(420, 18, 7f, ItemRarityID.Purple, Item.sellPrice(gold: 40), 70);
			Item.shoot = ModContent.ProjectileType<HolySpear>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.GetModPlayer<Wave6WeaponPlayer>().ascension >= Wave6WeaponPlayer.AscensionMax;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (player.altFunctionUse == 2) {
				w.ascension = 0;
				for (int i = 0; i < 12; i++) {
					Vector2 from = at + (i * MathHelper.TwoPi / 12).ToRotationVector2() * 520f;
					Projectile p = Projectile.NewProjectileDirect(source, from, (at - from).SafeNormalize(Vector2.UnitY) * 14f, type, damage, 3f, player.whoAmI, float.MaxValue);
					p.tileCollide = false;
					p.timeLeft = 37;
				}
				W5.Beam(source, at - new Vector2(0, 900f), at + new Vector2(0, 200f), damage * 3, player.whoAmI, W5Style.Light, DamageClass.Melee, 30);
				SoundEngine.PlaySound(SoundID.Item29, at);
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Vector2 from = at + new Vector2(i * 80f + Main.rand.NextFloat(-20, 20), -700f);
				Projectile.NewProjectile(source, from, (at - from).SafeNormalize(Vector2.UnitY) * 16f, type, damage / 2, 2f, player.whoAmI, at.Y);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().ascension >= Wave6WeaponPlayer.AscensionMax && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(player.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.GoldFlame, new Vector2(0, -1f), 100, default, 1.1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Glowcap Shamblers. Hits plant glowing spores; the fourth spore in one enemy bursts them all.</summary>
	public class ShamblersClub : W5Sword
	{
		public override void SetDefaults() => Sword(21, 30, 6f, ItemRarityID.Green, Item.sellPrice(silver: 80), 40);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			int spore = ModContent.ProjectileType<StickySpore>();
			if (StickingProjectile.CountIn(target, spore, player.whoAmI) >= 3) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == spore && p.owner == player.whoAmI && (int)p.ai[0] - 1 == target.whoAmI && p.ModProjectile is StickySpore s) {
						s.Pop();
					}
				}
				SoundEngine.PlaySound(SoundID.NPCDeath1 with { Pitch = 0.6f }, target.Center);
				return;
			}
			Vector2 spot = target.Center + Main.rand.NextVector2Circular(target.width * 0.4f, target.height * 0.4f);
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), spot, Vector2.Zero, spore, damageDone / 2 + 1, 0f, player.whoAmI, target.whoAmI + 1);
		}
	}

	/// <summary>Dropped by Echo Knights. Hits within a second of each other build a combo of up to five; each hit's echo grows with it.</summary>
	public class EchoKnightsBlade : W5Sword
	{
		public override void SetDefaults() => Sword(50, 20, 5f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 46);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.echoCombo = Math.Min(5, w.echoCombo + 1);
			w.echoComboTime = 60;
			float scale = 0.2f + w.echoCombo * 0.12f;
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoSlash>(),
				(int)(damageDone * scale) + 1, 0f, player.whoAmI, w.echoCombo);
			if (w.echoCombo == 5) {
				w.echoCombo = 0;
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.3f }, target.Center);
			}
		}
	}
}

// ============================== RANGED (12) ==============================
namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Hold to wind up, release to fling 2–6 pebbles. A full wind-up adds a heavy stone that shatters into gravel.</summary>
	public class PebbleShotsling : W5Gun
	{
		public override void SetDefaults() {
			Gun(9, 20, AmmoID.None, 1f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item1, 26, 26);
			Item.useAmmo = AmmoID.None;
			Item.channel = true;
			Item.UseSound = null;
			Item.shoot = ModContent.ProjectileType<ShotslingCharge>();
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddIngredient(ItemID.StoneBlock, 30).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Arrows become wispfire arrows that brand enemies. The third brand on one enemy detonates and frees three wisp motes.</summary>
	public class WispfireBow : W5Gun
	{
		public override void SetDefaults() => Gun(22, 24, AmmoID.Arrow, 9f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item5, 22, 44);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<WispArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Bullets become seeds that grow thorn bushes. Bushes near each other lash vines between them.</summary>
	public class Thornspitter : W5Gun
	{
		public override void SetDefaults() => Gun(30, 20, AmmoID.Bullet, 10f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item11);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<BushSeed>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Stand still to focus. A focused shot fires a piercing duel arrow that always crits.</summary>
	public class DuelistsLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(44, 22, AmmoID.Arrow, 11f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 24, 52);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.duelFocus < Wave6WeaponPlayer.DuelFocusTime) {
				return true;
			}
			w.duelFocus = 0;
			Projectile.NewProjectile(source, position, velocity * 1.3f, ModContent.ProjectileType<DuelArrow>(), damage * 2, knockback * 2f, player.whoAmI);
			SoundEngine.PlaySound(SoundID.Item102, position);
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.duelFocus >= Wave6WeaponPlayer.DuelFocusTime && Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(player.Center + Main.rand.NextVector2CircularEdge(24f, 24f), DustID.Silver, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Shots on the beat (shown by ticking sparks) deal double damage and wind the spring. Four on-beat shots in a row
	/// fire a ricocheting round that sheds gears. An off-beat shot lets the spring unwind.
	/// </summary>
	public class Escapement : W5Gun
	{
		public override void SetDefaults() => Gun(58, 12, AmmoID.Bullet, 12f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item11);

		private static bool OnBeat => Main.GameUpdateCount % 40 < 8;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			int round = ModContent.ProjectileType<EscapementRound>();
			if (!OnBeat) {
				w.overwind = 0;
				Projectile.NewProjectile(source, position, velocity, round, damage, knockback, player.whoAmI);
				return false;
			}
			w.overwind++;
			bool full = w.overwind >= 4;
			if (full) {
				w.overwind = 0;
			}
			Projectile.NewProjectile(source, position, velocity, round, damage * 2, knockback, player.whoAmI, full ? 1 : 0);
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.4f + w.overwind * 0.1f, Volume = 0.5f }, position);
			return false;
		}

		public override void HoldItem(Player player) {
			if (OnBeat && Main.GameUpdateCount % 40 == 0) {
				int wind = player.GetModPlayer<Wave6WeaponPlayer>().overwind;
				for (int i = 0; i < 4 + wind * 3; i++) {
					Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 24f, -6f), DustID.Copper, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1f).noGravity = true;
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Lobs pollen shells that plant flowers (up to three) which shoot petals at nearby enemies. Right-click detonates the flowers.</summary>
	public class PollenCannon : W5Gun
	{
		public override void SetDefaults() {
			Gun(80, 30, AmmoID.None, 10f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item61, 54, 26);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<PollenShell>();
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.ownedProjectileCounts[ModContent.ProjectileType<PollenFlower>()] > 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.ModProjectile is PollenFlower f) {
					f.Detonate();
				}
			}
			SoundEngine.PlaySound(SoundID.Item14, player.Center);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Hold to draw. A full draw looses a sun arrow that calls sunbeams down along its flight; a partial draw shoots your arrow.</summary>
	public class SunbargeBow : W5Gun
	{
		public override void SetDefaults() {
			Gun(95, 20, AmmoID.Arrow, 12f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item5, 24, 54);
			Item.channel = true;
			Item.UseSound = null;
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<SunbargeCharge>()] == 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.MountedCenter, velocity.SafeNormalize(Vector2.UnitX), ModContent.ProjectileType<SunbargeCharge>(), damage, knockback, player.whoAmI, type);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Firing heats the rifle. Hot rounds (above 70% heat) are solar flares that burn in a ring on hit.
	/// At full heat it overheats: a nova bursts around you and the rifle locks for a second and a half.
	/// </summary>
	public class CoronaRifle : W5Gun
	{
		public override void SetDefaults() => Gun(145, 16, AmmoID.Bullet, 14f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item40, 62, 26);

		public override bool CanUseItem(Player player) => player.GetModPlayer<Wave6WeaponPlayer>().coronaLock <= 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			bool hot = w.coronaHeat >= 70f;
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CoronaBullet>(), hot ? (int)(damage * 1.25f) : damage, knockback, player.whoAmI, hot ? 1 : 0);
			w.coronaHeat += 9f;
			if (w.coronaHeat >= 100f) {
				w.coronaHeat = 100f;
				w.coronaLock = 90;
				W5.Burst(source, player.Center, 160f, damage * 3, 8f, player.whoAmI, W5Style.Fire, DamageClass.Ranged);
				SoundEngine.PlaySound(SoundID.Item74, player.Center);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (Main.rand.NextFloat(100f) < w.coronaHeat * 0.4f) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 30f, -4f), w.coronaHeat >= 70f ? DustID.SolarFlare : DustID.Smoke,
					new Vector2(0, -1.5f), 100, default, 0.9f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bullets bounce on to the next enemy. A bullet that strikes three enemies joins them in a triangle of starlight.</summary>
	public class SextantGun : W5Gun
	{
		public override void SetDefaults() => Gun(150, 10, AmmoID.Bullet, 13f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item41);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<SextantBullet>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Bullets become holy shards that split on impact. Every seventh shot is a bell of light that tolls three times.</summary>
	public class LastRites : W5Gun
	{
		public override void SetDefaults() => Gun(330, 14, AmmoID.Bullet, 14f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item92, 64, 28);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (++w.riteCount >= 7) {
				w.riteCount = 0;
				Projectile.NewProjectile(source, position, velocity * 0.5f, ModContent.ProjectileType<RiteBell>(), damage, knockback, player.whoAmI);
				return false;
			}
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<RiteShard>(), damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Mirage Jackals. Throws three fangs that lodge in enemies. Right-click rips every lodged fang out.</summary>
	public class JackalFangs : W5Gun
	{
		public override void SetDefaults() {
			Gun(14, 20, AmmoID.None, 11f, ItemRarityID.Green, Item.sellPrice(silver: 80), SoundID.Item1, 24, 24);
			Item.useAmmo = AmmoID.None;
			Item.noUseGraphic = true;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.shoot = ModContent.ProjectileType<JackalFang>();
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				bool any = false;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI && p.ai[0] > 0 && p.ModProjectile is JackalFang f) {
						f.Rip();
						any = true;
					}
				}
				if (any) {
					SoundEngine.PlaySound(SoundID.NPCDeath1, player.Center);
				}
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.12f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}
	}

	/// <summary>Dropped by Echo Archers. Each shot is replayed twice by echo arrows from where you stood, a beat apart.</summary>
	public class HollowLongbow : W5Gun
	{
		public override void SetDefaults() => Gun(40, 24, AmmoID.Arrow, 10f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item5, 22, 48);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			for (int i = 1; i <= 2; i++) {
				Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<HollowEcho>(), (int)(damage * 0.5f), knockback, player.whoAmI, 0, i * 15);
			}
			return false;
		}
	}
}

// ============================== MAGIC (13) ==============================
namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Crystals shatter into seeking shards on enemies; on walls they embed as clusters that shoot shards for 5 s.</summary>
	public class GeodeWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(16, 6, 24, ModContent.ProjectileType<GeodeCrystal>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item43);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddIngredient(ItemID.Amethyst, 3).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Hold to gather up to five wisps around the cursor (mana for each); release to send them hunting.</summary>
	public class WispLantern : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(20, 4, 20, ModContent.ProjectileType<LanternChannel>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item8);
			Item.width = 22;
			Item.height = 30;
			Item.channel = true;
			Item.useStyle = ItemUseStyleID.Shoot;
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>A vine crawls along the ground toward the cursor, planting three blooms that burst when enemies come near.</summary>
	public class WildgrowthTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(30, 12, 30, ModContent.ProjectileType<GrowthVine>(), 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			float dir = Main.MouseWorld.X < player.Center.X ? -1f : 1f;
			Projectile.NewProjectile(source, player.Bottom + new Vector2(dir * 16f, -18f), new Vector2(dir * 7f, 0), type, damage / 2, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Casts gather blades around the cursor (up to six). Right-click launches them all at the enemy nearest the cursor; each blade in the volley adds 10%.</summary>
	public class FeintTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(46, 8, 16, ModContent.ProjectileType<FeintBlade>(), 1f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			List<Projectile> blades = new();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0) {
					blades.Add(p);
				}
			}
			if (player.altFunctionUse == 2) {
				NPC target = TargetingHelper.ClosestTarget(Main.MouseWorld, 400f);
				foreach (Projectile p in blades) {
					Vector2 to = target != null ? target.Center : Main.MouseWorld;
					p.ai[0] = 1;
					p.velocity = (to - p.Center).SafeNormalize(Vector2.UnitX) * 18f;
					p.damage = (int)(p.damage * (1f + 0.1f * blades.Count));
					p.netUpdate = true;
				}
				if (blades.Count > 0) {
					SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.4f }, player.Center);
				}
				return false;
			}
			if (blades.Count < 6) {
				Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, blades.Count);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Bolts fly out, then rewind back along their path, hitting again at double damage and slowing.</summary>
	public class ChronoSpark : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(56, 10, 18, ModContent.ProjectileType<ChronoBolt>(), 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item9);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Petals heal you 1 life per hit. At full life they store overgrowth instead; right-click releases it as a bloom burst.</summary>
	public class BloomheartStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(72, 12, 22, ModContent.ProjectileType<HeartPetal>(), 9f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item8);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.GetModPlayer<Wave6WeaponPlayer>().overgrowth >= 10;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<BloomBurst>(), damage * w.overgrowth / 5, 6f, player.whoAmI);
				w.overgrowth = 0;
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.15f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.overgrowth >= 10 && Main.rand.NextFloat() < w.overgrowth / 150f) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0, -1f, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bandaged hands burst from the ground under the cursor. Enemies they kill rise as mummies that fight for you (up to three).</summary>
	public class BookOfTheDead : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(105, 14, 24, ModContent.ProjectileType<TombHand>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item103);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			for (int i = -1; i <= 1; i++) {
				float x = at.X + i * 40f;
				float y = WorldHelper.TryFindGround(x, at.Y, out float g) ? g + 10f : at.Y + 30f;
				Projectile.NewProjectile(source, new Vector2(x, y), new Vector2(0, -9f), type, damage, 6f, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Casts alternate dawn and dusk flares. An enemy struck by both within 2 seconds is eclipsed for a heavy hit.</summary>
	public class DuskflareTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(150, 14, 18, ModContent.ProjectileType<DuskFlare>(), 12f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.duskNext = !w.duskNext;
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, w.duskNext ? 1 : 0);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Right-click opens a portal at the cursor (two at most). Bolts that enter one portal leave the other, aimed at an enemy and 60% stronger.</summary>
	public class AtlasOfElsewhere : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(175, 10, 14, ModContent.ProjectileType<AtlasBolt>(), 10f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				int portal = ModContent.ProjectileType<AtlasPortal>();
				Projectile oldest = null;
				int n = 0;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == portal && p.owner == player.whoAmI) {
						n++;
						if (oldest == null || p.timeLeft < oldest.timeLeft) {
							oldest = p;
						}
					}
				}
				if (n >= 2) {
					oldest?.Kill();
				}
				Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, portal, 0, 0f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item6, Main.MouseWorld);
				return false;
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Writes a sigil at the cursor. Casting on a sigil adds a verse (up to five) instead; it goes off 1.5 s after its last verse, stronger with each.</summary>
	public class ScriptureOfSilence : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(300, 20, 24, ModContent.ProjectileType<ScriptureSigil>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item29);
			Item.width = 30;
			Item.height = 34;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && Vector2.Distance(p.Center, at) < 70f && p.ModProjectile is ScriptureSigil s && s.Verses < 5) {
					s.AddVerse();
					return false;
				}
			}
			Projectile.NewProjectile(source, at, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Dropped by Sapling Sprites. Twigs snap in two on enemies; on the ground they become snares (up to six) that snap at whatever crosses them.</summary>
	public class TwigsnapWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(11, 5, 22, ModContent.ProjectileType<SnapTwig>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item8);
	}

	/// <summary>Dropped by Ink Phantoms. Quills pass through walls; half a second after one ends, the line it wrote strikes along its whole length.</summary>
	public class PhantomQuill : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(68, 8, 12, ModContent.ProjectileType<PhantomQuillBolt>(), 14f, ItemRarityID.Lime, Item.sellPrice(gold: 6), SoundID.Item8);
	}

	/// <summary>Dropped by Sun Priests. Hold to grow a sun at the staff's tip (mana drains while it grows); release to fling it.</summary>
	public class Sunstaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Defaults(90, 6, 20, ModContent.ProjectileType<HeldSun>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item20);
			Item.channel = true;
			Item.UseSound = null;
		}

		public override bool CanShoot(Player player) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == Item.shoot && p.owner == player.whoAmI && p.ai[1] == 0) {
					return false;
				}
			}
			return true;
		}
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

	/// <summary>Dropped by Clockwork Drones. Right-click marks the enemy nearest the cursor for your drones to focus.</summary>
	public class DroneRemote : W5MinionStaff
	{
		public override void SetDefaults() => Staff(50, ModContent.BuffType<RemoteDroneBuff>(), ModContent.ProjectileType<RemoteDrone>(), ItemRarityID.Pink, Item.sellPrice(gold: 4));

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.mana = player.altFunctionUse == 2 ? 0 : 10;
			Item.UseSound = player.altFunctionUse == 2 ? SoundID.Item115 : SoundID.Item44;
			return player.altFunctionUse != 2 || player.ownedProjectileCounts[Item.shoot] > 0;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				NPC target = TargetingHelper.ClosestTarget(Main.MouseWorld, 240f);
				if (target != null) {
					Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
					w.droneMark = target.whoAmI;
					w.droneMarkTime = 600;
					for (int i = 0; i < 16; i++) {
						Dust.NewDustPerfect(target.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.RedTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
					}
				}
				return false;
			}
			return base.Shoot(player, source, position, velocity, type, damage, knockback);
		}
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
