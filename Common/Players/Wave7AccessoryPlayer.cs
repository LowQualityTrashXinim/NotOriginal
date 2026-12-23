using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>Effects of the 60 wave 7 accessories. Each accessory only sets its flag here (see W7Accessory).</summary>
	public class Wave7AccessoryPlayer : ModPlayer
	{
		// ---- flags (reset every tick)
		public bool luckyPebble, featherAnklet, staticCoil, bandolier, manaThimble, huntersWhistle, mushroomCharm, sandbagBelt, fireflyLocket, boneDice;
		public bool heartbeatDrum, obsidianHeart, graniteCore, cactusShell, goldTooth, marbleLaurel, rootedSandals, quakeBoots, mycelialNetwork, mirageCloak;
		public bool wispWard, emberPouch, briarMantle, acornLocket, crystalHeart, pixieCharm, venomGland, titanGrip, retaliationSpring, arcanePrism;
		public bool sunleafBloom, ectoplasmVeil, beetleCarapace, frostCore, turtleShell, phoenixPlume, lunarCompass, fragmentPrism, tidepoolCharm, duelistSash;
		public bool spectrumLens, gearbox, echoCharm, permafrostBand, indexCard, pollinatorWreath, scarabBrooch, cometTail, penumbralShroud, meridianLine;
		public bool lookingGlass, primordialEmber, godsparkLocket, sandTimer, thornyCorsage, challengeGauntlet, tuningPeg, errantQuill, snowglobe, plumeQuill;

		// ---- state
		public int staticCharge;
		private int manaIdle;
		private int whistleTime;
		private int drumHits;
		private int rageTime;
		private int attackIdle;
		private float fallFrom = -1f;
		private int cloakTime;
		private int wardCooldown;
		private int crystalCooldown;
		private int springTime;
		private int carapaceStacks;
		private int carapaceTime;
		private int shellCooldown;
		private int shellTime;
		private readonly int[] classHit = new int[4];
		private int lensCount;
		private int lastSelected = -1;
		private int gearTime;
		private readonly List<(int npc, int damage, int time)> echoes = new();
		private readonly Dictionary<int, int> indexed = new();
		private int pollinateCooldown;
		private int glassCooldown;
		private int sparkHits;
		private int lastLife;
		private int pegTarget = -1;
		private int pegStacks;
		private int pegTime;
		private int globeCooldown;

		public override void ResetEffects() {
			luckyPebble = featherAnklet = staticCoil = bandolier = manaThimble = huntersWhistle = mushroomCharm = sandbagBelt = fireflyLocket = boneDice = false;
			heartbeatDrum = obsidianHeart = graniteCore = cactusShell = goldTooth = marbleLaurel = rootedSandals = quakeBoots = mycelialNetwork = mirageCloak = false;
			wispWard = emberPouch = briarMantle = acornLocket = crystalHeart = pixieCharm = venomGland = titanGrip = retaliationSpring = arcanePrism = false;
			sunleafBloom = ectoplasmVeil = beetleCarapace = frostCore = turtleShell = phoenixPlume = lunarCompass = fragmentPrism = tidepoolCharm = duelistSash = false;
			spectrumLens = gearbox = echoCharm = permafrostBand = indexCard = pollinatorWreath = scarabBrooch = cometTail = penumbralShroud = meridianLine = false;
			lookingGlass = primordialEmber = godsparkLocket = sandTimer = thornyCorsage = challengeGauntlet = tuningPeg = errantQuill = snowglobe = plumeQuill = false;
		}

		private static int ClassIndex(DamageClass c) =>
			c.CountsAsClass(DamageClass.Melee) ? 0 : c.CountsAsClass(DamageClass.Ranged) ? 1 : c.CountsAsClass(DamageClass.Magic) ? 2 : c.CountsAsClass(DamageClass.Summon) ? 3 : -1;

		private int EnemiesNear(float range) {
			int n = 0;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.CanBeChasedBy() && npc.Distance(Player.Center) < range) {
					n++;
				}
			}
			return n;
		}

		// ------------------------------------------------------------------ stats
		public override void PostUpdateEquips() {
			if (sandbagBelt) {
				Player.noKnockback = true;
				Player.moveSpeed -= 0.05f;
			}
			if (marbleLaurel) {
				float missing = 1f - Player.statLife / (float)Player.statLifeMax2;
				Player.GetDamage(DamageClass.Generic) += Math.Min(0.2f, (int)(missing * 20f) * 0.01f);
			}
			if (rageTime > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.1f;
			}
			if (briarMantle && Player.statLife < Player.statLifeMax2 / 2) {
				Player.statDefense += 12;
			}
			if (pixieCharm) {
				Player.wingTimeMax = (int)(Player.wingTimeMax * 1.3f);
			}
			if (titanGrip) {
				Player.GetDamage(DamageClass.Melee) += 0.12f;
				Player.GetKnockback(DamageClass.Melee) += 0.25f;
				Player.GetAttackSpeed(DamageClass.Melee) -= 0.1f;
			}
			if (shellTime > 0) {
				Player.statDefense += 20;
				Player.endurance += 0.15f;
			}
			if (tidepoolCharm && (Player.wet || Main.raining && Player.ZoneOverworldHeight)) {
				Player.moveSpeed += 0.2f;
			}
			if (duelistSash && EnemiesNear(480f) == 1) {
				Player.GetDamage(DamageClass.Generic) += 0.18f;
				Player.statDefense += 8;
			}
			if (gearbox && Player.selectedItem != lastSelected) {
				lastSelected = Player.selectedItem;
				gearTime = 240;
			}
			if (gearTime > 0) {
				Player.GetAttackSpeed(DamageClass.Generic) += 0.15f;
			}
			if (penumbralShroud) {
				Point t = Player.Center.ToTileCoordinates();
				if (Lighting.Brightness(t.X, t.Y) < 0.3f) {
					Player.GetDamage(DamageClass.Generic) += 0.18f;
					Player.GetCritChance(DamageClass.Generic) += 8f;
				}
			}
			if (lunarCompass) {
				int kinds = 0;
				foreach (int t in classHit) {
					if (t > 0) {
						kinds++;
					}
				}
				Player.GetDamage(DamageClass.Generic) += 0.05f * kinds;
			}
			if (fragmentPrism) {
				DamageClass[] cycle = { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon };
				Player.GetDamage(cycle[(int)(Main.GameUpdateCount / 600 % 4)]) += 0.2f;
				Player.GetDamage(DamageClass.Generic) += 0.05f;
			}
			if (indexCard) {
				Player.GetDamage(DamageClass.Generic) += Math.Min(0.15f, indexed.Count * 0.03f);
			}
			if (primordialEmber) {
				Player.GetDamage(DamageClass.Generic) += 0.1f;
			}
			if (godsparkLocket) {
				Player.GetDamage(DamageClass.Generic) += 0.12f;
				Player.GetCritChance(DamageClass.Generic) += 8f;
				Player.statDefense += 6;
			}
			if (sandTimer && Main.GameUpdateCount % 1200 < 360) {
				Player.GetAttackSpeed(DamageClass.Generic) += 0.25f;
			}
			if (cloakTime > 0) {
				Player.aggro -= 1500;
			}
		}

		public override void UpdateLifeRegen() {
			if (mushroomCharm && Player.velocity == Vector2.Zero) {
				Player.lifeRegen += 8;
			}
			if (rootedSandals && Player.velocity.Y == 0f) {
				Point below = (Player.Bottom + new Vector2(0, 8f)).ToTileCoordinates();
				Tile t = Main.tile[below.X, below.Y];
				if (t.HasTile && TileID.Sets.Grass[t.TileType]) {
					Player.lifeRegen += 6;
					Player.statDefense += 6;
				}
			}
			if (sunleafBloom && Main.dayTime && Player.ZoneOverworldHeight) {
				Point at = Player.Center.ToTileCoordinates();
				if (Lighting.Brightness(at.X, at.Y) > 0.7f) {
					Player.lifeRegen += 6;
				}
			}
			if (tidepoolCharm && (Player.wet || Main.raining && Player.ZoneOverworldHeight)) {
				Player.lifeRegen += 6;
			}
		}

		// ------------------------------------------------------------------ every tick
		public override void PostUpdate() {
			if (manaIdle < 600) {
				manaIdle++;
			}
			if (whistleTime > 0) {
				whistleTime--;
			}
			if (rageTime > 0) {
				rageTime--;
			}
			if (cloakTime > 0) {
				cloakTime--;
			}
			if (wardCooldown > 0) {
				wardCooldown--;
			}
			if (crystalCooldown > 0) {
				crystalCooldown--;
			}
			if (springTime > 0) {
				springTime--;
			}
			if (carapaceTime > 0 && --carapaceTime == 0) {
				carapaceStacks = 0;
			}
			if (shellCooldown > 0) {
				shellCooldown--;
			}
			if (shellTime > 0) {
				shellTime--;
			}
			if (gearTime > 0) {
				gearTime--;
			}
			if (pollinateCooldown > 0) {
				pollinateCooldown--;
			}
			if (glassCooldown > 0) {
				glassCooldown--;
			}
			if (globeCooldown > 0) {
				globeCooldown--;
			}
			if (pegTime > 0 && --pegTime == 0) {
				pegStacks = 0;
			}
			for (int i = 0; i < 4; i++) {
				if (classHit[i] > 0) {
					classHit[i]--;
				}
			}
			if (attackIdle < 600) {
				attackIdle++;
			}
			if (Player.itemAnimation > 0) {
				attackIdle = 0;
			}
			if (indexed.Count > 0 && Main.GameUpdateCount % 30 == 0) {
				List<int> drop = new();
				foreach (var kv in indexed) {
					if (Main.GameUpdateCount - (uint)kv.Value > 600) {
						drop.Add(kv.Key);
					}
				}
				foreach (int k in drop) {
					indexed.Remove(k);
				}
			}

			if (Player.whoAmI != Main.myPlayer) {
				return;
			}

			if (featherAnklet && Player.controlUp && Player.velocity.Y > 3f) {
				Player.velocity.Y = 3f;
				Player.fallStart = (int)(Player.position.Y / 16f);
			}
			if (staticCoil && Math.Abs(Player.velocity.X) > 4f && staticCharge < 180) {
				staticCharge++;
				if (staticCharge == 180) {
					SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.4f }, Player.Center);
				}
			}
			if (staticCharge >= 180 && Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Electric, 0, 0, 100, default, 0.6f).noGravity = true;
			}
			// Quake Boots: remember where a fall started, burst on landing.
			if (quakeBoots) {
				if (Player.velocity.Y > 0f && fallFrom < 0f) {
					fallFrom = Player.position.Y;
				}
				else if (Player.velocity.Y == 0f && fallFrom >= 0f) {
					float tiles = (Player.position.Y - fallFrom) / 16f;
					if (tiles > 10f) {
						int dmg = (int)(20 + tiles * 2f);
						W5.Burst(Player.GetSource_FromThis("QuakeBoots"), Player.Bottom, 60f + tiles * 3f, dmg, 6f, Player.whoAmI, W5Style.Sand, DamageClass.Generic);
						SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f }, Player.Bottom);
					}
					fallFrom = -1f;
				}
			}
			else {
				fallFrom = -1f;
			}
			// Wisp Ward: a wisp circles you and eats one hostile projectile every 10 s.
			if (wispWard) {
				Vector2 wisp = Player.Center + (Main.GameUpdateCount * 0.08f).ToRotationVector2() * 40f;
				if (wardCooldown == 0) {
					Dust.NewDustPerfect(wisp, DustID.GreenTorch, Vector2.Zero, 100, default, 1.3f).noGravity = true;
					foreach (Projectile p in Main.ActiveProjectiles) {
						if (p.hostile && p.damage > 0 && p.Distance(wisp) < 28f) {
							p.Kill();
							wardCooldown = 420;
							Player.AddBuff(ModContent.BuffType<WispWardCooldown>(), 420);
							SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.5f }, wisp);
							break;
						}
					}
				}
			}
			// Phoenix Plume: flying leaves a trail of fire.
			if (phoenixPlume && Player.wingsLogic > 0 && Player.velocity.Y != 0f && Player.wingTime < Player.wingTimeMax && Main.GameUpdateCount % 6 == 0) {
				Projectile f = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Phoenix"), Player.Bottom, Vector2.Zero, ModContent.ProjectileType<Content.Items.Accessories.PhoenixFlame>(), 60, 0f, Player.whoAmI);
				f.DamageType = DamageClass.Generic;
			}
			// Comet Tail: falling fast drops stardust.
			if (cometTail && Player.velocity.Y > 8f && Main.GameUpdateCount % 5 == 0) {
				W6Shoot.Bolt(Player.GetSource_FromThis("Comet"), Player.Center, new Vector2(Main.rand.NextFloat(-2f, 2f), -2f), 70, 0f, Player.whoAmI, 6, 1, 0, true);
			}
			// Snowglobe: a frost nova every 15 s when enemies are close.
			if (snowglobe && globeCooldown == 0 && EnemiesNear(200f) > 0) {
				globeCooldown = 900;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && npc.Distance(Player.Center) < 200f && !npc.boss) {
						Wave7NPC.Of(npc).frozen = 60;
					}
				}
				W5.Burst(Player.GetSource_FromThis("Snowglobe"), Player.Center, 200f, 60, 2f, Player.whoAmI, W5Style.Ice, DamageClass.Generic);
				SoundEngine.PlaySound(SoundID.Item30, Player.Center);
			}
			// Echo Charm: delayed repeat hits.
			for (int i = echoes.Count - 1; i >= 0; i--) {
				var e = echoes[i];
				if (--e.time > 0) {
					echoes[i] = e;
					continue;
				}
				echoes.RemoveAt(i);
				NPC n = Main.npc[e.npc];
				if (n.active && n.life > 0 && !n.friendly) {
					Player.ApplyDamageToNPC(n, e.damage, 0f, 0, false);
					Dust.NewDustPerfect(n.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 1.5f).noGravity = true;
				}
			}
			// Thorny Corsage: big heals release petals.
			if (thornyCorsage && lastLife > 0 && Player.statLife - lastLife >= 10) {
				for (int i = 0; i < 6; i++) {
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Corsage"), Player.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 8f, ModContent.ProjectileType<StormPetal>(), 60, 1f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
				}
			}
			lastLife = Player.statLife;
		}

		// ------------------------------------------------------------------ attacking
		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (luckyPebble && Main.rand.Next(100) < 6) {
				modifiers.SourceDamage *= 2f;
			}
			if (boneDice) {
				int roll = Main.rand.Next(6);
				if (roll == 5) {
					modifiers.SourceDamage *= 2f;
				}
				else if (roll == 0 && !Player.GetModPlayer<ComboPlayer>().gamblersKit) {
					modifiers.SourceDamage *= 0.9f;
				}
			}
			if (graniteCore && attackIdle >= 300) {
				modifiers.SourceDamage *= 2f;
				modifiers.SetCrit();
				attackIdle = 0;
			}
			if (cactusShell && m.pricked > 0) {
				modifiers.SourceDamage *= 1.12f;
			}
			if (springTime > 0) {
				modifiers.SourceDamage *= 1.6f;
				springTime = 0;
			}
			if (spectrumLens && ++lensCount % 3 == 0) {
				modifiers.SourceDamage *= 1.35f;
				modifiers.ArmorPenetration += 15;
			}
			if (permafrostBand && target.HasBuff(ModContent.BuffType<Chilled>())) {
				modifiers.SourceDamage *= 1.12f;
			}
			if (lookingGlass && glassCooldown == 0) {
				glassCooldown = 300;
				modifiers.SourceDamage *= 2.5f;
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.4f, Pitch = 0.6f }, target.Center);
			}
			if (challengeGauntlet && target.boss) {
				modifiers.SourceDamage *= 1.08f;
			}
			if (tuningPeg) {
				if (pegTarget == target.whoAmI && pegTime > 0) {
					modifiers.SourceDamage *= 1f + 0.02f * pegStacks;
				}
			}
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (huntersWhistle && whistleTime > 0 && proj.IsMinionOrSentryRelated) {
				modifiers.SourceDamage *= 1.15f;
			}
			if (meridianLine && Vector2.Distance(Wave7AmmoProjectile.Of(proj).spawnPos, proj.Center) > 25 * 16f) {
				modifiers.SourceDamage *= 1.3f;
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (huntersWhistle && ProjectileID.Sets.IsAWhip[proj.type]) {
				whistleTime = 240;
			}
			if (pollinatorWreath && proj.IsMinionOrSentryRelated && pollinateCooldown == 0) {
				pollinateCooldown = 60;
				Player.Heal(2);
			}
			if (arcanePrism && target.life <= 0 && proj.CountsAsClass(DamageClass.Magic) && Player.HeldItem.mana > 0) {
				Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + Player.HeldItem.mana);
			}
			if (plumeQuill && hit.Crit && proj.CountsAsClass(DamageClass.Magic) && Player.whoAmI == Main.myPlayer) {
				W6Shoot.Bolt(Player.GetSource_FromThis("Plume"), Player.Center, (target.Center - Player.Center).SafeNormalize(Vector2.UnitY) * 12f, Math.Max(1, damageDone * 3 / 4), 0f, Player.whoAmI, 6, 1);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			Wave7NPC m = Wave7NPC.Of(target);
			IEntitySource src = Player.GetSource_FromThis("W7Accessory");
			int cls = ClassIndex(hit.DamageType);
			if (cls >= 0) {
				classHit[cls] = 300;
			}
			if (staticCoil && staticCharge >= 180) {
				staticCharge = 0;
				NPC other = W5.ClosestExcept(target.Center, 400f, target.whoAmI);
				if (other != null) {
					W5.Beam(src, target.Center, other.Center, Math.Max(1, damageDone / 2), Player.whoAmI, W5Style.Electric, DamageClass.Generic, 10);
				}
				W5.Burst(src, target.Center, 40f, Math.Max(1, damageDone / 2), 2f, Player.whoAmI, W5Style.Electric, DamageClass.Generic, target.whoAmI);
			}
			if (fireflyLocket && hit.Crit) {
				W6Shoot.Bolt(src, target.Center, Main.rand.NextVector2CircularEdge(6f, 6f), Math.Max(1, damageDone * 3 / 5), 0f, Player.whoAmI, 6, 1);
			}
			if (heartbeatDrum && ++drumHits >= 10) {
				drumHits = 0;
				Player.Heal(6);
			}
			if (goldTooth && target.life <= 0 && target.value > 0 && !target.SpawnedFromStatue) {
				int[] coins = Terraria.Utils.CoinsSplit((long)(target.value * (Player.GetModPlayer<ComboPlayer>().misersTooth ? 0.6f : 0.4f)));
				int[] ids = { ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin };
				for (int i = 0; i < 4; i++) {
					if (coins[i] > 0) {
						Item.NewItem(target.GetSource_Death(), target.Hitbox, ids[i], coins[i]);
					}
				}
			}
			if (mycelialNetwork) {
				m.spores = Math.Min(5, m.spores + 1);
				m.sporeTime = 180;
			}
			if (emberPouch && target.life > 0 && Main.rand.NextBool(4)) {
				target.AddBuff(BuffID.OnFire, 180);
			}
			if (emberPouch && target.life <= 0 && (target.onFire || target.onFire2 || target.onFire3)) {
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.CanBeChasedBy() && n.whoAmI != target.whoAmI && n.Distance(target.Center) < 128f) {
						n.AddBuff(BuffID.OnFire3, 240);
					}
				}
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(target.Center, DustID.Torch, Main.rand.NextVector2Circular(6f, 6f), 100, default, 1.4f).noGravity = true;
				}
			}
			if (briarMantle && Player.statLife < Player.statLifeMax2 / 2) {
				target.AddBuff(BuffID.Poisoned, 300);
			}
			if (acornLocket && target.life <= 0 && Main.rand.NextBool(6) && !target.SpawnedFromStatue) {
				Item.NewItem(target.GetSource_Death(), target.Hitbox, ItemID.Heart);
			}
			if (venomGland && (hit.DamageType.CountsAsClass(DamageClass.Melee) || hit.DamageType.CountsAsClass(DamageClass.SummonMeleeSpeed))) {
				target.AddBuff(BuffID.Venom, 240);
			}
			if (echoCharm && Main.rand.NextBool(5) && echoes.Count < 20) {
				echoes.Add((target.whoAmI, Math.Max(1, damageDone / 2), 20));
			}
			if (permafrostBand && !target.HasBuff(ModContent.BuffType<Chilled>()) && !m.chilledOnce) {
				m.chilledOnce = true;
				W5.ApplyStyleDebuff(target, W5Style.Ice);
			}
			if (indexCard) {
				indexed[target.type] = (int)Main.GameUpdateCount;
			}
			if (frostCore && Main.rand.NextBool(5)) {
				W5.ApplyStyleDebuff(target, W5Style.Ice);
			}
			if (primordialEmber && Main.rand.NextBool(5)) {
				int[] debuffs = { BuffID.OnFire3, BuffID.Frostburn2, BuffID.Poisoned, BuffID.Venom, BuffID.CursedInferno, BuffID.Ichor, BuffID.ShadowFlame };
				target.AddBuff(debuffs[Main.rand.Next(debuffs.Length)], 180);
			}
			if (godsparkLocket && ++sparkHits >= 10) {
				sparkHits = 0;
				W5.Beam(src, target.Center - new Vector2(0, 700f), target.Center + new Vector2(0, 40f), damageDone * 3, Player.whoAmI, W5Style.Light, DamageClass.Generic, 16);
				SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, target.Center);
			}
			if (tuningPeg) {
				if (pegTarget != target.whoAmI) {
					pegTarget = target.whoAmI;
					pegStacks = 0;
				}
				pegStacks = Math.Min(10, pegStacks + 1);
				pegTime = 60;
			}
			if (errantQuill && hit.Crit) {
				Projectile b = Projectile.NewProjectileDirect(src, target.Center, Vector2.Zero, ModContent.ProjectileType<DelayedBurst>(), Math.Max(1, damageDone * 3 / 4), 2f, Player.whoAmI, 60, 50f, (int)W5Style.Ink);
				b.DamageType = DamageClass.Generic;
			}
		}

		public override bool CanConsumeAmmo(Item weapon, Item ammo) => !(bandolier && Main.rand.Next(100) < 25);

		public override void ModifyManaCost(Item item, ref float reduce, ref float mult) {
			if (manaThimble && manaIdle >= 180) {
				mult = 0f;
			}
		}

		public override void OnConsumeMana(Item item, int manaConsumed) => manaIdle = 0;

		// ------------------------------------------------------------------ getting hit
		public override bool FreeDodge(Player.HurtInfo info) {
			if (ectoplasmVeil && info.DamageSource.SourceProjectileType > 0 && Main.rand.Next(100) < 15) {
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 80 : 40);
				for (int i = 0; i < 10; i++) {
					Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.DungeonSpirit, 0, 0, 100, default, 1.2f).noGravity = true;
				}
				return true;
			}
			return false;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (crystalHeart && crystalCooldown == 0) {
				modifiers.FinalDamage *= 0.5f;
			}
			if (beetleCarapace && carapaceStacks > 0) {
				modifiers.FinalDamage *= 1f - 0.15f * carapaceStacks;
			}
		}

		public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers) {
			if (frostCore && npc.HasBuff(ModContent.BuffType<Chilled>())) {
				modifiers.FinalDamage *= 0.9f;
			}
			if (challengeGauntlet && npc.boss) {
				modifiers.FinalDamage *= 1.08f;
			}
			if (cactusShell) {
				Wave7NPC.Of(npc).pricked = 240;
			}
			if (obsidianHeart) {
				npc.AddBuff(BuffID.OnFire, 180);
			}
		}

		public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers) {
			if (challengeGauntlet && proj.hostile) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.boss) {
						modifiers.FinalDamage *= 1.08f;
						break;
					}
				}
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			IEntitySource src = Player.GetSource_FromThis("W7Hurt");
			if (obsidianHeart) {
				rageTime = 120;
			}
			if (mirageCloak) {
				cloakTime = 180;
				for (int i = 0; i < 15; i++) {
					Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Sand, 0, 0, 150, default, 1.2f).noGravity = true;
				}
			}
			if (crystalHeart && crystalCooldown == 0) {
				crystalCooldown = 900;
				Player.AddBuff(ModContent.BuffType<CrystalHeartCooldown>(), 900);
				SoundEngine.PlaySound(SoundID.Shatter, Player.Center);
				for (int i = 0; i < 6; i++) {
					Projectile s = Projectile.NewProjectileDirect(src, Player.Center, (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 9f, ProjectileID.CrystalShard, 50, 1f, Player.whoAmI);
					s.DamageType = DamageClass.Generic;
				}
			}
			if (retaliationSpring) {
				springTime = 180;
			}
			if (beetleCarapace) {
				carapaceStacks = Math.Min(3, carapaceStacks + 1);
				carapaceTime = 300;
			}
			if (turtleShell && shellCooldown == 0 && Player.statLife < Player.statLifeMax2 / 4) {
				shellCooldown = 3600;
				shellTime = 300;
				SoundEngine.PlaySound(SoundID.Item37, Player.Center);
			}
			if (scarabBrooch) {
				for (int i = 0; i < 4; i++) {
					W6Shoot.Bolt(src, Player.Center, Main.rand.NextVector2CircularEdge(7f, 7f), 100, 1f, Player.whoAmI, 6, 1);
				}
			}
		}
	}
}
