using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Signature effects of the combo accessories (<see cref="Templates.ComboAccessory"/>). Each combo sets its flag in
	/// its Synergy; everything it does beyond its two parts lives here. Fixed damage numbers are raised by the player's
	/// damage bonuses (<see cref="Scaled"/>). Effects that hit enemies don't trigger from this file's own bursts and beams.
	/// </summary>
	public class ComboPlayer : ModPlayer
	{
		public bool gamblersKit, wanderersHearth, misersTooth, brambleMantle, magmaHeart, venomousGrip, clockworkGauntlet,
			longshotBandolier, arcaneThimble, scriveningQuills, beekeepersWhistle, shellguard, zephyrCharm, stormfrostSpurs,
			hoarfrostBand, vengeanceCoil, twilightAmulet, resonantPeg, heartwoodDrum, marbleBastion, mycelialHeart, ghostVeil,
			bedrockBoots, wispSanctum, marionetteOssuary, scarabLocket, spectralRefractor, chronoGyre, moonlitLantern,
			sunbloomCorsage, stormglassGlobe, starfirePlume, championsSash, lunarLens, emberOfGods, atlasPrism, collapsar;

		// ---- state
		Vector2 hearth = Vector2.Zero;
		int stillTicks, gildedTime, overclockHits, overclockTime, heartbeatTime, bedrockTime, carapaceTime, sunbloomTime;
		int hurtCooldown, procCooldown, wispTimer, starTimer, stormTimer, sparkTimer, collapseCooldown, ghostCooldown;
		int pegTarget = -1, pegHits, pegLastHit, valor, valorTime, prismHits, lensReady, lastLife;
		int coilCharge;
		readonly int[] footnotes = new int[Main.maxNPCs];
		readonly int[] tookRecent = new int[300]; // damage taken per tick over the last 5s (ring buffer)
		float wasFallingSpeed;

		static readonly DamageClass[] Cycle = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon };

		public override void ResetEffects() {
			gamblersKit = wanderersHearth = misersTooth = brambleMantle = magmaHeart = venomousGrip = clockworkGauntlet = false;
			longshotBandolier = arcaneThimble = scriveningQuills = beekeepersWhistle = shellguard = zephyrCharm = stormfrostSpurs = false;
			hoarfrostBand = vengeanceCoil = twilightAmulet = resonantPeg = heartwoodDrum = marbleBastion = mycelialHeart = ghostVeil = false;
			bedrockBoots = wispSanctum = marionetteOssuary = scarabLocket = spectralRefractor = chronoGyre = moonlitLantern = false;
			sunbloomCorsage = stormglassGlobe = starfirePlume = championsSash = lunarLens = emberOfGods = atlasPrism = collapsar = false;
		}

		IEntitySource Src => Player.GetSource_Accessory(Player.HeldItem);
		bool Mine => Player.whoAmI == Main.myPlayer;
		int Scaled(float baseDamage) => Math.Max(1, (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(baseDamage));

		// Bolts this file spawns are remembered (by projectile identity) so they can't set off more combo effects.
		static readonly System.Collections.Generic.HashSet<int> spawned = new System.Collections.Generic.HashSet<int>();

		static Projectile Mark(Projectile p) {
			if (spawned.Count > 500) {
				spawned.Clear();
			}
			spawned.Add(p.identity);
			return p;
		}

		static bool OwnProc(Projectile p) => p.type == ModContent.ProjectileType<W5Burst>() || p.type == ModContent.ProjectileType<W5Beam>() || spawned.Contains(p.identity);

		// ------------------------------------------------------------------ per tick

		public override void PostUpdateEquips() {
			Tick();
			if (atlasPrism) {
				Player.GetDamage(Cycle[(int)(Main.GameUpdateCount / 1200 % 4)]) += 0.3f;
				Player.GetArmorPenetration(DamageClass.Summon) += 10;
			}
			if (stormfrostSpurs && Player.velocity.Length() > 3.9f) {
				Player.GetDamage(DamageClass.Generic) += 0.15f;
			}
			if (wanderersHearth && hearth != Vector2.Zero && Player.DistanceSQ(hearth) < 96f * 96f) {
				Player.lifeRegen += 6;
				Player.statDefense += 6;
			}
			if (misersTooth && gildedTime > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.08f;
				Player.statDefense += 4;
			}
			if (clockworkGauntlet && overclockTime > 0) {
				Player.GetAttackSpeed(DamageClass.Generic) += 0.25f;
			}
			if (zephyrCharm && Player.velocity.Y != 0f && !Player.mount.Active) {
				Player.GetDamage(DamageClass.Generic) += 0.12f;
			}
			if (twilightAmulet) {
				// Sun Disk Amulet's other half: the night bonus by day, the day bonus by night.
				if (Main.dayTime) {
					Player.GetCritChance(DamageClass.Generic) += 5;
				}
				else {
					Player.GetDamage(DamageClass.Generic) += 0.1f;
				}
			}
			if (heartwoodDrum && heartbeatTime > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.1f;
				Player.lifeRegen += 8;
			}
			if (marbleBastion) {
				if (Player.statLife < Player.statLifeMax2 / 2) {
					Player.statDefense += 10;
				}
				else if (Player.statLife >= Player.statLifeMax2 * 9 / 10) {
					Player.GetCritChance(DamageClass.Generic) += 10;
				}
			}
			if (bedrockBoots && bedrockTime > 0) {
				Player.statDefense += 15;
			}
			if (scarabLocket && carapaceTime > 0) {
				Player.statDefense += 20;
			}
			if (moonlitLantern && !Main.dayTime) {
				Player.GetCritChance(DamageClass.Generic) += 10;
			}
			if (sunbloomCorsage && sunbloomTime > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.12f;
			}
			if (stormglassGlobe && (Player.wet || (Main.raining && Player.ZoneOverworldHeight))) {
				Player.GetDamage(DamageClass.Generic) += 0.1f;
				Player.statDefense += 10;
			}
			if (championsSash && valor > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.02f * valor;
			}
		}

		void Tick() {
			Decrement(ref gildedTime, ref overclockTime, ref heartbeatTime, ref bedrockTime, ref carapaceTime, ref sunbloomTime);
			Decrement(ref hurtCooldown, ref procCooldown, ref collapseCooldown, ref ghostCooldown, ref valorTime, ref lensReady);
			if (valorTime == 0) {
				valor = 0;
			}
			tookRecent[Main.GameUpdateCount % 300] = 0;
		}

		static void Decrement(ref int a, ref int b, ref int c, ref int d, ref int e, ref int f) {
			if (a > 0) a--;
			if (b > 0) b--;
			if (c > 0) c--;
			if (d > 0) d--;
			if (e > 0) e--;
			if (f > 0) f--;
		}

		public override void PostUpdate() {
			// Wanderer's Hearth: standing still for 2s plants a hearth here.
			if (wanderersHearth) {
				stillTicks = Player.velocity == Vector2.Zero && Player.itemAnimation == 0 ? stillTicks + 1 : 0;
				if (stillTicks == 120) {
					hearth = Player.Bottom - new Vector2(0f, 8f);
				}
				if (hearth != Vector2.Zero && Main.netMode != NetmodeID.Server && Main.rand.NextBool(4)) {
					Dust d = Dust.NewDustPerfect(hearth + Main.rand.NextVector2Circular(10f, 4f), DustID.Torch, new Vector2(0f, -1.5f), 0, default, 1.2f);
					d.noGravity = true;
				}
			}
			else {
				hearth = Vector2.Zero;
			}

			// Bedrock Boots: landing after falling faster than 50 mph (about 10 pixels per tick).
			if (bedrockBoots && wasFallingSpeed > 10f && Player.velocity.Y == 0f) {
				bedrockTime = 180;
			}
			wasFallingSpeed = Player.velocity.Y;

			// Sunbloom Corsage: healing 10 or more life in one tick.
			if (sunbloomCorsage && lastLife > 0 && Player.statLife - lastLife >= 10) {
				sunbloomTime = 300;
			}
			lastLife = Player.statLife;

			if (!Mine) {
				return;
			}
			// Wisp Sanctum: a second wisp fires every 2s.
			if (wispSanctum && ++wispTimer >= 120) {
				NPC t = W5.ClosestExcept(Player.Center, 500f, -1);
				if (t != null) {
					wispTimer = 0;
					Projectile p = Mark(W6Shoot.Bolt(Src, Player.Center, (t.Center - Player.Center).SafeNormalize(Vector2.UnitY) * 9f, Scaled(40), 1f, Player.whoAmI, HColor.Wisp, 1));
					p.DamageType = DamageClass.Generic;
				}
			}
			// Starfire Plume: while flying, a star falls on the nearest enemy every 0.5s.
			if (starfirePlume && Player.velocity.Y != 0f && Player.wingTime < Player.wingTimeMax && ++starTimer >= 30) {
				NPC t = W5.ClosestExcept(Player.Center, 600f, -1);
				if (t != null) {
					starTimer = 0;
					Vector2 from = t.Center + new Vector2(Main.rand.NextFloat(-80f, 80f), -500f);
					Projectile p = Mark(W6Shoot.Bolt(Src, from, (t.Center - from).SafeNormalize(Vector2.UnitY) * 16f, Scaled(60), 1f, Player.whoAmI, HColor.Star, 1));
					p.DamageType = DamageClass.Generic;
				}
			}
			// Stormfrost Spurs: while fast, a static spark every 1s.
			if (stormfrostSpurs && Player.velocity.Length() > 3.9f && ++sparkTimer >= 60) {
				NPC t = W5.ClosestExcept(Player.Center, 400f, -1);
				if (t != null) {
					sparkTimer = 0;
					W5.Beam(Src, Player.Center, t.Center, Scaled(40), Player.whoAmI, W5Style.Electric, DamageClass.Generic);
					t.AddBuff(ModContent.BuffType<Chilled>(), 120);
				}
			}
			// Stormglass Globe: in water or rain, lightning every 4s.
			if (stormglassGlobe && (Player.wet || (Main.raining && Player.ZoneOverworldHeight)) && ++stormTimer >= 240) {
				NPC t = W5.ClosestExcept(Player.Center, 480f, -1);
				if (t != null) {
					stormTimer = 0;
					W5.Beam(Src, t.Center - new Vector2(0f, 600f), t.Center, Scaled(80), Player.whoAmI, W5Style.Electric, DamageClass.Generic);
				}
			}
			// Chrono Gyre: every 20s, heal back 20% of the damage you took in the last 5s.
			if (chronoGyre && Main.GameUpdateCount % 1200 == 0) {
				int sum = 0;
				foreach (int d in tookRecent) {
					sum += d;
				}
				int heal = sum / 5;
				if (heal > 0) {
					Player.Heal(heal);
				}
			}
			// Collapsar: enemy projectiles within 4 tiles have a 1 in 3 chance to collapse (one roll per second).
			if (collapsar && collapseCooldown <= 0) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.hostile && p.damage > 0 && p.DistanceSQ(Player.Center) < 64f * 64f) {
						collapseCooldown = 60;
						if (Main.rand.NextBool(3)) {
							for (int i = 0; i < 12; i++) {
								Dust.NewDustPerfect(p.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f).noGravity = true;
							}
							p.Kill();
						}
						break;
					}
				}
			}
		}

		// ------------------------------------------------------------------ hitting enemies

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Modify(target, item.DamageType, false, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			Modify(target, proj.DamageType, true, ref modifiers);
			// Longshot Bandolier: ranged hits from more than 40 tiles away always crit.
			if (longshotBandolier && proj.CountsAsClass(DamageClass.Ranged) && Player.DistanceSQ(target.Center) > 640f * 640f) {
				modifiers.SetCrit();
			}
		}

		void Modify(NPC target, DamageClass type, bool projectile, ref NPC.HitModifiers modifiers) {
			if (gamblersKit && Main.rand.NextBool(25)) {
				modifiers.SourceDamage *= 5f;
				CombatText.NewText(target.Hitbox, Color.Gold, "JACKPOT", true);
			}
			if (venomousGrip && target.HasBuff(BuffID.Venom) && (type.CountsAsClass(DamageClass.Melee) || type.CountsAsClass(DamageClass.SummonMeleeSpeed))) {
				modifiers.SourceDamage *= 1.2f;
			}
			if (hoarfrostBand && target.HasBuff(ModContent.BuffType<Chilled>())) {
				modifiers.SourceDamage *= 1.25f;
			}
			if (arcaneThimble && type.CountsAsClass(DamageClass.Magic) && Player.statMana >= Player.statManaMax2) {
				modifiers.SourceDamage *= 1.15f;
			}
			if (moonlitLantern && target.HasBuff(BuffID.Confused)) {
				modifiers.CritDamage *= 1.3f;
			}
			if (emberOfGods) {
				int debuffs = 0;
				for (int i = 0; i < target.buffType.Length; i++) {
					if (target.buffTime[i] > 0 && Main.debuff[target.buffType[i]]) {
						debuffs++;
					}
				}
				modifiers.SourceDamage *= 1f + Math.Min(5, debuffs) * 0.06f;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, hit, item.DamageType, null);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (OwnProc(proj)) {
				return;
			}
			OnAnyHit(target, hit, proj.DamageType, proj);
		}

		void OnAnyHit(NPC target, NPC.HitInfo hit, DamageClass type, Projectile proj) {
			if (!Mine) {
				return;
			}
			Vector2 at = target.Center;
			if (venomousGrip && target.HasBuff(BuffID.Venom) && (type.CountsAsClass(DamageClass.Melee) || type.CountsAsClass(DamageClass.SummonMeleeSpeed)) && Main.rand.NextBool(4)) {
				W5.Burst(Src, at, 80f, (int)(hit.Damage * 0.3f), 1f, Player.whoAmI, W5Style.Spore, type, target.whoAmI);
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && n.DistanceSQ(at) < 80f * 80f) {
						n.AddBuff(BuffID.Venom, 240);
					}
				}
			}
			if (clockworkGauntlet && ++overclockHits >= 20) {
				overclockHits = 0;
				overclockTime = 240;
			}
			if (scriveningQuills && hit.Crit && type.CountsAsClass(DamageClass.Magic) && ++footnotes[target.whoAmI] >= 5) {
				footnotes[target.whoAmI] = 0;
				W5.Burst(Src, at, 80f, hit.Damage * 2, 2f, Player.whoAmI, W5Style.Ink, type);
			}
			if (beekeepersWhistle && proj != null && ProjectileID.Sets.IsAWhip[proj.type] && procCooldown <= 0) {
				procCooldown = 30;
				for (int i = 0; i < 3; i++) {
					Projectile bee = Mark(Projectile.NewProjectileDirect(Src, Player.Center, Main.rand.NextVector2CircularEdge(5f, 5f), ProjectileID.Bee, Math.Max(1, hit.Damage / 2), 0f, Player.whoAmI));
					bee.DamageType = DamageClass.Summon;
				}
			}
			if (hoarfrostBand && target.HasBuff(ModContent.BuffType<Chilled>()) && Main.rand.NextBool(6)) {
				W5.Burst(Src, at, 64f, (int)(hit.Damage * 0.75f), 1f, Player.whoAmI, W5Style.Ice, type, target.whoAmI);
			}
			if (vengeanceCoil && coilCharge > 0) {
				W5.Burst(Src, at, 112f, coilCharge, 3f, Player.whoAmI, W5Style.Electric, DamageClass.Generic);
				coilCharge = 0;
			}
			if (resonantPeg) {
				if (target.whoAmI == pegTarget && Main.GameUpdateCount - pegLastHit <= 60) {
					pegHits++;
				}
				else {
					pegTarget = target.whoAmI;
					pegHits = 1;
				}
				pegLastHit = (int)Main.GameUpdateCount;
				if (pegHits >= 10) {
					pegHits = 0;
					W5.Burst(Src, at, 96f, (int)(hit.Damage * 1.5f), 2f, Player.whoAmI, W5Style.Music, type);
				}
			}
			if (marionetteOssuary && proj != null && proj.IsMinionOrSentryRelated && Main.rand.NextBool(10)) {
				W5.Burst(Src, target.Bottom, 48f, hit.Damage, 3f, Player.whoAmI, W5Style.Bone, DamageClass.Summon);
			}
			if (spectralRefractor && proj != null && (type.CountsAsClass(DamageClass.Ranged) || type.CountsAsClass(DamageClass.Magic)) && ++prismHits >= 3) {
				prismHits = 0;
				for (int i = 0; i < 3; i++) {
					Projectile p = Mark(W6Shoot.Bolt(Src, at, Main.rand.NextVector2CircularEdge(8f, 8f), Math.Max(1, (int)(hit.Damage * 0.3f)), 1f, Player.whoAmI, HColor.Holy, 1));
					p.DamageType = type;
				}
			}
			if (championsSash && target.boss) {
				valor = Math.Min(10, valor + 1);
				valorTime = 180;
			}
			if (target.life <= 0) {
				OnKillNPC(target);
			}
			if (lunarLens && lensReady <= 0) {
				lensReady = 300;
				W5.Beam(Src, at - new Vector2(0f, 500f), at, (int)(hit.Damage * 1.5f), Player.whoAmI, W5Style.Lunar, type, 18);
			}
		}

		public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource) => coilCharge = 0;

		// Mycelial Heart: kills heal 4 life and burst into a spore cloud (CD 0.5s).
		void OnKillNPC(NPC npc) {
			if (!mycelialHeart || !Mine || procCooldown > 0) {
				return;
			}
			procCooldown = 30;
			Player.Heal(4);
			W5.Burst(Src, npc.Center, 80f, Scaled(50), 1f, Player.whoAmI, W5Style.Spore, DamageClass.Generic);
		}

		// ------------------------------------------------------------------ getting hit

		public override void OnHurt(Player.HurtInfo info) {
			tookRecent[Main.GameUpdateCount % 300] += info.Damage;
			if (!Mine) {
				return;
			}
			if (brambleMantle && hurtCooldown <= 0) {
				hurtCooldown = 60;
				for (int i = 0; i < 6; i++) {
					Projectile p = Mark(W6Shoot.Bolt(Src, Player.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 8f, Scaled(25), 1f, Player.whoAmI, HColor.Leaf, 0, 0, true));
					p.DamageType = DamageClass.Generic;
				}
			}
			if (magmaHeart) {
				W5.Burst(Src, Player.Center, 96f, Scaled(Math.Max(40, info.Damage * 3)), 4f, Player.whoAmI, W5Style.Fire, DamageClass.Generic);
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && n.DistanceSQ(Player.Center) < 96f * 96f) {
						n.AddBuff(BuffID.OnFire, 300);
					}
				}
			}
			if (vengeanceCoil) {
				coilCharge = Scaled(Math.Max(50, info.Damage * 2));
			}
			if (scarabLocket) {
				carapaceTime = 240;
			}
		}

		// Ghost Veil: runs after the game sets your invincibility, so the extra second isn't overwritten.
		public override void PostHurt(Player.HurtInfo info) {
			if (ghostVeil && ghostCooldown <= 0) {
				ghostCooldown = 600;
				Player.immuneTime += 60;
			}
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (brambleMantle) {
				npc.AddBuff(BuffID.Poisoned, 300);
			}
			// Shellguard: below 50% life, attackers take the damage you took and are knocked away.
			if (shellguard && Player.statLife < Player.statLifeMax2 / 2 && Mine) {
				Player.ApplyDamageToNPC(npc, hurtInfo.Damage, 9f, npc.Center.X > Player.Center.X ? 1 : -1, false);
			}
		}

		// ------------------------------------------------------------------ pickups

		public override bool OnPickup(Item item) {
			if (misersTooth && item.IsACoin) {
				gildedTime = 300;
			}
			if (heartwoodDrum && (item.type == ItemID.Heart || item.type == ItemID.CandyApple || item.type == ItemID.CandyCane)) {
				heartbeatTime = 300;
			}
			return true;
		}
	}
}
