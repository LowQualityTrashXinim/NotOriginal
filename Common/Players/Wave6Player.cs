using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles.Friendly;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Common.Players
{
	/// <summary>Wave 6: the 40 accessories and 20 potions. See docs/DESIGN.md (Wave 6). Runs on the owner's client unless noted.</summary>
	public class Wave6Player : ModPlayer
	{
		// ---------------------------------------------------------------- boss accessories
		public bool heartwoodSeed, sporeSac, matriarchVeil, crackedBell, sirensHeart, prismCore, frozenHeart, annotatedCodex, heraldsFeather, hollowMirror, firstPage;
		public bool loamHeart, keepersWick, colossusBark, riposteCharm, mainspring, bloomSeed, sovereignsCartouche, eclipseScale, cartographersCompass, halo;
		// ---------------------------------------------------------------- upgrades
		public bool pyromancer, ecosystem, carillon, cometStompers, wardensChains, reapersLedger, thornguard, glacialCore, vigil, grandLedger;
		// ---------------------------------------------------------------- standalone
		public bool burrowlingPaw, wispJar, gearworkGauntlet, mirageShard, knightsCrest, pollenSachet, sunDisk, mothDust, atlasFragment;
		// ---------------------------------------------------------------- potions
		public bool kindred, staticCharge, pinata, lastBreath, gambler, vampire, chillAura, guard, homing, bloodlust;
		public bool prospector, lumina, stormcall, anglersLuck, rebound, echo, quickdraw, spite, gale, fuse;

		private int seedHits, sporeTimer, prismTimer, tremorTimer, cartoucheTimer, compassTimer, eclipseTimer, wispTimer, petalTimer, gearHits;
		private int riposteCrits, mainspringTimer, codexCooldown, featherCooldown, dodgeCooldown, haloCooldown, stormTimer, galeCooldown, chillTimer;
		private int kindredHits, charge, guardTimer, frenzy, echoHits, fuseCount, healCooldown, vampCooldown, sparkCooldown;
		private bool mainspringReady, quickdrawReady;
		private int lastHeldType;
		private int lastHitNPC = -1;

		public override void ResetEffects() {
			heartwoodSeed = sporeSac = matriarchVeil = crackedBell = sirensHeart = prismCore = frozenHeart = annotatedCodex = heraldsFeather = hollowMirror = firstPage = false;
			loamHeart = keepersWick = colossusBark = riposteCharm = mainspring = bloomSeed = sovereignsCartouche = eclipseScale = cartographersCompass = halo = false;
			pyromancer = ecosystem = carillon = cometStompers = wardensChains = reapersLedger = thornguard = glacialCore = vigil = grandLedger = false;
			burrowlingPaw = wispJar = gearworkGauntlet = mirageShard = knightsCrest = pollenSachet = sunDisk = mothDust = atlasFragment = false;
			kindred = staticCharge = pinata = lastBreath = gambler = vampire = chillAura = guard = homing = bloodlust = false;
			prospector = lumina = stormcall = anglersLuck = rebound = echo = quickdraw = spite = gale = fuse = false;
		}

		private IEntitySource Src => Player.GetSource_FromThis();
		private bool Mine => Player.whoAmI == Main.myPlayer;

		private Projectile Bolt(Vector2 pos, Vector2 vel, int damage, int color, int behaviour = 1, bool shard = true) {
			Projectile p = Projectile.NewProjectileDirect(Src, pos, vel, shard ? ModContent.ProjectileType<FShard>() : ModContent.ProjectileType<FOrb>(), damage, 1f, Player.whoAmI, color, behaviour);
			p.DamageType = DamageClass.Generic;
			return p;
		}

		// ---------------------------------------------------------------- stats
		public override void PostUpdateEquips() {
			if (sirensHeart) {
				Player.gills = true;
				Player.accFlipper = true;
				if (Player.wet) {
					Player.GetDamage(DamageClass.Generic) += 0.15f;
				}
			}
			if (frozenHeart) {
				Player.statDefense += 6;
			}
			if (colossusBark && Player.velocity.LengthSquared() < 0.01f) {
				Player.endurance += 0.2f;
				Player.thorns += 0.5f;
			}
			if (eclipseScale) {
				if (eclipseTimer / 480 % 2 == 0) {
					Player.GetDamage(DamageClass.Generic) += 0.12f;
				}
				else {
					Player.statDefense += 12;
				}
			}
			if (bloomSeed && Player.statLife < Player.statLifeMax2 / 2) {
				Player.lifeRegen += 6;
			}
			if (ecosystem) Player.maxMinions += 1;
			if (thornguard) {
				Player.statDefense += 4;
				Player.thorns += 1f;
			}
			if (vigil) Player.GetDamage(DamageClass.Generic) += 0.08f;
			if (grandLedger) Player.GetCritChance(DamageClass.Generic) += 5;
			if (burrowlingPaw) Player.pickSpeed -= 0.25f;
			if (gearworkGauntlet) Player.GetAttackSpeed(DamageClass.Melee) += 0.08f;
			if (knightsCrest) Player.statDefense += 8;
			if (sunDisk) {
				if (Main.dayTime) Player.GetDamage(DamageClass.Generic) += 0.1f;
				else Player.GetCritChance(DamageClass.Generic) += 5;
			}
			if (atlasFragment) {
				Player.maxMinions += 1;
				Player.maxTurrets += 1;
				Player.GetDamage(DamageClass.Generic) += 0.05f;
			}
			if (heartwoodSeed && Main.dayTime && Player.ZoneOverworldHeight) {
				Player.lifeRegen += 2;
			}
		}

		// ---------------------------------------------------------------- per tick
		public override void PostUpdate() {
			eclipseTimer++;
			if (codexCooldown > 0) codexCooldown--;
			if (featherCooldown > 0) featherCooldown--;
			if (dodgeCooldown > 0) dodgeCooldown--;
			if (haloCooldown > 0) haloCooldown--;
			if (galeCooldown > 0) galeCooldown--;
			if (healCooldown > 0) healCooldown--;
			if (vampCooldown > 0) vampCooldown--;
			if (sparkCooldown > 0) sparkCooldown--;
			if (frenzy > 0) frenzy--;
			guardTimer++;
			if (!Mine) {
				return;
			}
			if (keepersWick || wispJar) {
				Lighting.AddLight(Player.Center, 0.4f, 0.9f, 0.75f);
			}
			if (sporeSac && ++sporeTimer >= 240) {
				sporeTimer = 0;
				Projectile p = Projectile.NewProjectileDirect(Src, Player.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(), 30, 0f, Player.whoAmI, 1.2f);
				p.DamageType = DamageClass.Generic;
			}
			if (prismCore && ++prismTimer >= 300) {
				NPC t = TargetingHelper.ClosestTarget(Player.Center, 600f, true);
				if (t != null) {
					prismTimer = 0;
					W5.Beam(Src, Player.Center, t.Center + (t.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 80f, 60, Player.whoAmI, W5Style.Light, DamageClass.Generic);
				}
			}
			if (loamHeart && Player.velocity.Y == 0f && ++tremorTimer >= 240) {
				tremorTimer = 0;
				W5.Burst(Src, Player.Bottom, 140f, 25, 8f, Player.whoAmI, W5Style.Sand, DamageClass.Generic);
			}
			if (sovereignsCartouche && ++cartoucheTimer >= 360 && TargetingHelper.ClosestTarget(Player.Center, 200f) != null) {
				cartoucheTimer = 0;
				W5.Burst(Src, Player.Center, 160f, 80, 4f, Player.whoAmI, W5Style.Sand, DamageClass.Generic);
			}
			if (cartographersCompass && ++compassTimer >= 300) {
				compassTimer = 0;
				Vector2 cell = new Vector2(MathF.Round(Main.MouseWorld.X / 150f) * 150f, MathF.Round(Main.MouseWorld.Y / 150f) * 150f);
				Projectile p = Projectile.NewProjectileDirect(Src, cell, Vector2.Zero, ModContent.ProjectileType<DelayedBurst>(), 150, 3f, Player.whoAmI, 30, 75f, (int)W5Style.Star);
				p.DamageType = DamageClass.Generic;
			}
			if (wispJar && ++wispTimer >= 90) {
				NPC t = TargetingHelper.ClosestTarget(Player.Center, 500f, true);
				if (t != null) {
					wispTimer = 0;
					Bolt(Player.Center, (t.Center - Player.Center).SafeNormalize(Vector2.UnitY) * 6f, 18, HColor.Wisp, 1, false);
				}
			}
			if (bloomSeed && Player.statLife < Player.statLifeMax2 / 2 && ++petalTimer >= 120) {
				NPC t = TargetingHelper.ClosestTarget(Player.Center, 500f);
				if (t != null) {
					petalTimer = 0;
					Bolt(Player.Center, (t.Center - Player.Center).SafeNormalize(Vector2.UnitY) * 9f, 70, HColor.Petal);
				}
			}
			if (mainspring && !mainspringReady && ++mainspringTimer >= 600) {
				mainspringTimer = 0;
				mainspringReady = true;
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.5f }, Player.Center);
			}
			if (heraldsFeather && Player.justJumped && featherCooldown <= 0) {
				featherCooldown = 120;
				for (int i = -1; i <= 1; i++) {
					Vector2 from = Player.Center + new Vector2(i * 90f, -500f);
					Bolt(from, new Vector2(0, 16f), 60, HColor.Star, 2).tileCollide = false;
				}
			}
			if (gale && Player.justJumped && galeCooldown <= 0) {
				galeCooldown = 60;
				W5.Burst(Src, Player.Bottom, 110f, 10, 11f, Player.whoAmI, W5Style.Water, DamageClass.Generic);
			}
			if (chillAura && ++chillTimer >= 20) {
				chillTimer = 0;
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && !n.boss && Vector2.DistanceSquared(n.Center, Player.Center) < 150f * 150f) {
						n.AddBuff(ModContent.BuffType<Chilled>(), 60);
					}
				}
			}
			if (stormcall && Main.raining && Player.ZoneOverworldHeight && ++stormTimer >= 180) {
				NPC t = TargetingHelper.ClosestTarget(Player.Center, 700f);
				if (t != null) {
					stormTimer = 0;
					W5.Beam(Src, t.Center - new Vector2(Main.rand.NextFloat(-60, 60), 800f), t.Center, 60, Player.whoAmI, W5Style.Electric, DamageClass.Generic, 16);
					SoundEngine.PlaySound(SoundID.Thunder with { Volume = 0.5f }, t.Center);
				}
			}
			if (staticCharge && charge < 100) {
				charge += (int)Math.Min(3f, Player.velocity.Length() * 0.25f);
			}
			if (quickdraw) {
				int held = Player.HeldItem.type;
				if (held != lastHeldType && Player.HeldItem.damage > 0) {
					quickdrawReady = true;
				}
				lastHeldType = held;
			}
		}

		// ---------------------------------------------------------------- shooting
		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (mainspring && mainspringReady) {
				mainspringReady = false;
				Projectile.NewProjectile(source, position, velocity.RotatedBy(0.08f), type, damage, knockback, Player.whoAmI);
			}
			if (annotatedCodex && codexCooldown <= 0 && (item.DamageType.CountsAsClass(DamageClass.Magic) || item.DamageType.CountsAsClass(DamageClass.Ranged)) && Main.rand.NextBool(7)) {
				codexCooldown = 20;
				Projectile.NewProjectile(source, position, velocity.RotatedBy(-0.08f), type, damage / 2, knockback, Player.whoAmI);
			}
			if (fuse && ++fuseCount % 8 == 0) {
				Projectile p = Projectile.NewProjectileDirect(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<DelayedBurst>(), (int)(damage * 1.5f), 4f,
					Player.whoAmI, 40, 110f, (int)W5Style.Fire);
				p.DamageType = item.DamageType;
			}
			return true;
		}

		public override void ModifyCaughtFish(Item fish) {
			if (anglersLuck && Main.rand.NextBool(4) && fish.maxStack > 1) {
				fish.stack *= 2;
			}
		}

		// ---------------------------------------------------------------- hits dealt
		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers, null);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers, proj);

		private void ModifyAnyHit(NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			if (Wave5Player.IsEffectProjectile(proj)) {
				return;
			}
			if (keepersWick && Vector2.Distance(target.Center, Player.Center) < 250f) {
				modifiers.FinalDamage *= 1.08f;
			}
			if (riposteCharm && riposteCrits > 0) {
				riposteCrits--;
				modifiers.SetCrit();
			}
			if (firstPage && !target.GetGlobalNPC<Wave6HitNPC>().pagedByMe) {
				target.GetGlobalNPC<Wave6HitNPC>().pagedByMe = true;
				modifiers.SourceDamage *= 3f;
			}
			if (pyromancer && (target.onFire || target.onFire2 || target.onFire3)) {
				modifiers.FinalDamage *= 1.1f;
			}
			if (carillon && target.HasBuff<Lulled>()) {
				modifiers.FinalDamage *= 1.2f;
			}
			if (wardensChains && target.HasBuff<Snared>()) {
				modifiers.FinalDamage *= 1.15f;
			}
			if (glacialCore && target.HasBuff<Chilled>()) {
				modifiers.FinalDamage *= 1.1f;
			}
			if (gambler) {
				int roll = Main.rand.Next(15);
				if (roll == 0) {
					modifiers.SourceDamage *= 3f;
				}
				else if (roll == 1) {
					modifiers.SourceDamage *= 0.25f;
				}
			}
			if (quickdraw && quickdrawReady) {
				quickdrawReady = false;
				modifiers.SourceDamage *= 2f;
			}
			if (guard) {
				// nothing on hits dealt
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, hit, null, item.DamageType);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, hit, proj, proj.DamageType);

		private void OnAnyHit(NPC target, NPC.HitInfo hit, Projectile proj, DamageClass dc) {
			if (!Mine || Wave5Player.IsEffectProjectile(proj) || target.friendly) {
				return;
			}
			bool killed = target.life <= 0;
			bool minion = proj != null && proj.IsMinionOrSentryRelated;
			if (heartwoodSeed && ++seedHits % 6 == 0) {
				W5.Burst(Src, target.Bottom, 60f, Math.Max(10, hit.Damage / 3), 2f, Player.whoAmI, W5Style.Leaf, DamageClass.Generic);
			}
			if (gearworkGauntlet && dc.CountsAsClass(DamageClass.Melee) && ++gearHits % 6 == 0) {
				NPC other = W5.ClosestExcept(target.Center, 500f, target.whoAmI) ?? target;
				Bolt(target.Center, (other.Center - target.Center).SafeNormalize(Vector2.UnitY) * 12f, Math.Max(10, hit.Damage / 2), HColor.Brass, 0);
			}
			if (mothDust && hit.Crit && !target.boss) {
				target.AddBuff(BuffID.Confused, 120);
			}
			if (frenzy > 0 && sparkCooldown <= 0) {
				sparkCooldown = 10;
				Bolt(target.Center, Main.rand.NextVector2CircularEdge(8f, 8f), Math.Max(1, hit.Damage / 4), HColor.Blood);
			}
			if (staticCharge && charge >= 100) {
				charge = 0;
				W5.Burst(Src, target.Center, 90f, hit.Damage * 3 / 10 + 20, 2f, Player.whoAmI, W5Style.Electric, DamageClass.Generic);
			}
			if (echo && ++echoHits % 6 == 0) {
				Projectile p = Projectile.NewProjectileDirect(Src, target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(), Math.Max(1, hit.Damage / 2), 0f, Player.whoAmI, target.whoAmI);
				p.DamageType = dc;
			}
			if (kindred && minion && ++kindredHits % 15 == 0) {
				Heal(2);
			}
			if (pinata && !target.boss && target.lifeMax > 5 && Main.rand.NextBool(30)) {
				Player.QuickSpawnItem(Src, ItemID.SilverCoin);
			}
			if (cometStompers && Player.Bottom.Y < target.Top.Y && Player.velocity.Y > 1f) {
				W5.Burst(Src, target.Center, 120f, Math.Max(20, hit.Damage), 3f, Player.whoAmI, W5Style.Star, DamageClass.Generic);
			}
			lastHitNPC = target.whoAmI;
			if (killed) {
				if (pollenSachet && healCooldown <= 0) {
					healCooldown = 30;
					Heal(2);
				}
				if (reapersLedger && target.life <= 0 && hit.InstantKill) {
					Heal(10);
				}
				if (vampire && vampCooldown <= 0) {
					vampCooldown = 60;
					Heal(2);
				}
				if (bloodlust) {
					frenzy = 180;
				}
				if (prospector && (Player.ZoneDirtLayerHeight || Player.ZoneRockLayerHeight) && Main.rand.NextBool(8)) {
					int[] ores = Main.hardMode
						? new int[] { ItemID.CobaltOre, ItemID.PalladiumOre, ItemID.MythrilOre, ItemID.OrichalcumOre, ItemID.AdamantiteOre, ItemID.TitaniumOre }
						: new int[] { ItemID.CopperOre, ItemID.TinOre, ItemID.IronOre, ItemID.LeadOre, ItemID.SilverOre, ItemID.TungstenOre, ItemID.GoldOre, ItemID.PlatinumOre };
					Player.QuickSpawnItem(Src, ores[Main.rand.Next(ores.Length)], Main.rand.Next(2, 5));
				}
			}
		}

		private void Heal(int amount) {
			if (Player.statLife >= Player.statLifeMax2) {
				return;
			}
			amount = Math.Min(amount, Player.statLifeMax2 - Player.statLife);
			Player.statLife += amount;
			Player.HealEffect(amount);
		}

		// ---------------------------------------------------------------- hits taken
		public override bool FreeDodge(Player.HurtInfo info) {
			if (dodgeCooldown > 0 || !Mine) {
				return false;
			}
			int chance = matriarchVeil ? 12 : mirageShard ? 8 : 0;
			if (chance > 0 && Main.rand.Next(100) < chance) {
				dodgeCooldown = 60;
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 90 : 60);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Sand, 0, -2f, 100, default, 1.3f).noGravity = true;
				}
				return true;
			}
			return false;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (guard && guardTimer >= 600) {
				modifiers.FinalDamage *= 0.5f;
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			guardTimer = 0;
			if (!Mine) {
				return;
			}
			if (riposteCharm) {
				riposteCrits = 3;
			}
			if (crackedBell) {
				for (int i = 0; i < 8; i++) {
					Bolt(Player.Center, (MathHelper.TwoPi * i / 8f).ToRotationVector2() * 9f, 40, HColor.Brass, 0);
				}
			}
			if (knightsCrest) {
				for (int i = 0; i < 4; i++) {
					Bolt(Player.Center, (MathHelper.PiOver4 + MathHelper.PiOver2 * i).ToRotationVector2() * 10f, 50, HColor.Steel, 0);
				}
			}
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (!Mine) {
				return;
			}
			if (frozenHeart && !npc.boss) {
				npc.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
			if (rebound) {
				W5.Burst(Src, npc.Center, 20f, 1, 12f, Player.whoAmI, W5Style.Steel, DamageClass.Generic);
			}
			if (spite) {
				Bolt(Player.Center, (npc.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 10f, hurtInfo.Damage * 3, HColor.Blood, 1, false);
			}
		}

		public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo) {
			if (!Mine) {
				return;
			}
			NPC near = TargetingHelper.ClosestTarget(Player.Center, 900f);
			if (hollowMirror && Main.rand.NextBool(4) && near != null) {
				Bolt(Player.Center, (near.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 14f, hurtInfo.Damage * 2, HColor.Steel, 1);
			}
			if (spite && near != null) {
				Bolt(Player.Center, (near.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 10f, hurtInfo.Damage * 3, HColor.Blood, 1, false);
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (halo && haloCooldown <= 0) {
				haloCooldown = 180 * 60;
				Player.statLife = 1;
				Player.SetImmuneTimeForAllTypes(300);
				if (Mine) {
					CombatText.NewText(Player.Hitbox, new Color(255, 245, 200), Language.GetTextValue("Mods.NotOriginal.Misc.Forsaken"), true);
					SoundEngine.PlaySound(SoundID.Item29, Player.Center);
				}
				return false;
			}
			return true;
		}

		public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) {
			if (lastBreath && Mine) {
				W5.Burst(Src, Player.Center, 300f, 500, 10f, Player.whoAmI, W5Style.Fire, DamageClass.Generic);
			}
		}
	}

	/// <summary>Per-enemy flags that only the local player needs.</summary>
	public class Wave6HitNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool pagedByMe;
	}

	/// <summary>Homing and Lumina potions act on every projectile the player fires.</summary>
	public class Wave6PotionProjectile : GlobalProjectile
	{
		public override void AI(Projectile projectile) {
			if (!projectile.friendly || projectile.hostile || projectile.owner < 0 || projectile.owner >= Main.maxPlayers || projectile.npcProj) {
				return;
			}
			Player owner = Main.player[projectile.owner];
			if (!owner.active) {
				return;
			}
			Wave6Player w6 = owner.GetModPlayer<Wave6Player>();
			if (w6.lumina && projectile.damage > 0) {
				Lighting.AddLight(projectile.Center, 0.5f, 0.45f, 0.3f);
			}
			if (w6.homing && projectile.damage > 0 && !projectile.minion && !projectile.sentry && projectile.velocity.LengthSquared() > 4f
				&& (projectile.DamageType.CountsAsClass(DamageClass.Ranged) || projectile.DamageType.CountsAsClass(DamageClass.Magic))
				&& projectile.aiStyle != ProjAIStyleID.Boomerang && !Main.projPet[projectile.type]) {
				NPC t = TargetingHelper.ClosestTarget(projectile.Center, 300f);
				if (t != null) {
					float speed = projectile.velocity.Length();
					projectile.velocity = Vector2.Lerp(projectile.velocity, (t.Center - projectile.Center).SafeNormalize(Vector2.Zero) * speed, 0.03f);
				}
			}
		}
	}
}
