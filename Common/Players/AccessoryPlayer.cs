using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>Effects of the mod's ten accessories. See docs/DESIGN.md (Wave 3).</summary>
	public class AccessoryPlayer : ModPlayer
	{
		public bool seedlingPouch;
		public bool mycelialLocket;
		public bool tollingCharm;
		public bool sirensLullaby;
		public bool tuningFork;
		public bool frostbiteSpurs;
		public bool marginalia;
		public bool cometTail;
		public bool deferredHourglass;
		public bool fracturedSelf;
		public bool antJar;
		public bool ambushVeil;
		public bool graveLantern;
		public bool refractingLens;
		public bool appraiserMonocle;
		public bool pressureValve;
		public bool thornheart;
		public bool gyroscope;
		public bool echoLedger;
		public bool polymathSpark;

		private int idleTicks;
		private bool ambushReady;
		private readonly List<int> souls = new List<int>(); // remaining life of each soul, in ticks
		private int soulTimer;
		private int hoverNPC = -1;
		private int hoverTicks;
		private int pressure;
		private int thornCharges;
		private int lastFastDir;
		private int lastFastTick;
		private int gyroCooldown;
		private int ledgerDamage;
		private int ledgerTimer;
		private int lastClass = -1;
		private int lastClassTick;
		/// <summary>Polymath's Spark: when each class (melee, ranged, magic, summon) last hit.</summary>
		private readonly int[] classTicks = new int[4];
		private int sparkCooldown;

		public const int TollingCharmCooldown = 8 * 60;
		public const int LullabyCooldown = 15 * 60;

		private int stillTimer;
		private int tollTimer;
		private int lullabyTimer;
		private int forkTarget = -1;
		private int forkStreak;
		private int stepTimer;
		private int cometTimer;
		private int marginaliaUses;
		private int deferredDamage;
		private int deferredTimer;
		private int deferredHits;

		private struct PendingEcho
		{
			public int Due;
			public int Type;
			public Vector2 Velocity;
			public int Damage;
			public float Knockback;
		}

		private readonly List<PendingEcho> echoes = new List<PendingEcho>();
		private int tick;

		public override void ResetEffects() {
			seedlingPouch = false;
			mycelialLocket = false;
			tollingCharm = false;
			sirensLullaby = false;
			tuningFork = false;
			frostbiteSpurs = false;
			marginalia = false;
			cometTail = false;
			deferredHourglass = false;
			fracturedSelf = false;
			antJar = false;
			ambushVeil = false;
			graveLantern = false;
			refractingLens = false;
			appraiserMonocle = false;
			pressureValve = false;
			thornheart = false;
			gyroscope = false;
			echoLedger = false;
			polymathSpark = false;
		}

		public override void PostUpdate() {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			tick++;
			SeedlingPouchTick();
			TollingCharmTick();
			LullabyTick();
			SpursTick();
			CometTick();
			MarginaliaTick();
			DeferredTick();
			Wave4Tick();
		}

		private void Wave4Tick() {
			// Ambusher's Veil
			if (Player.itemAnimation > 0) {
				idleTicks = 0;
			}
			else if (ambushVeil && ++idleTicks >= 180 && !ambushReady) {
				ambushReady = true;
				SoundEngine.PlaySound(SoundID.Item24 with { Volume = 0.4f }, Player.Center);
			}
			if (!ambushVeil) {
				ambushReady = false;
			}
			if (ambushReady && Main.rand.NextBool(8)) {
				Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Sand, 0, 0, 150, default, 0.8f).noGravity = true;
			}

			// Grave Lantern: souls orbit you and fire bolts.
			for (int i = souls.Count - 1; i >= 0; i--) {
				if (--souls[i] <= 0 || !graveLantern) {
					souls.RemoveAt(i);
				}
			}
			for (int i = 0; i < souls.Count; i++) {
				float a = Main.GameUpdateCount * 0.05f + i * MathHelper.TwoPi / souls.Count;
				if (Main.rand.NextBool(3)) {
					Dust.NewDustPerfect(Player.Center + a.ToRotationVector2() * 40f, DustID.BlueTorch, Vector2.Zero, 100, default, 1f).noGravity = true;
				}
			}
			if (souls.Count > 0 && ++soulTimer >= 120) {
				soulTimer = 0;
				NPC target = TargetingHelper.ClosestTarget(Player.Center, 700f);
				if (target != null) {
					int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(20);
					for (int i = 0; i < souls.Count; i++) {
						Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("GraveLantern"), Player.Center, Main.rand.NextVector2CircularEdge(6f, 6f),
							ModContent.ProjectileType<SoulBolt>(), damage, 1f, Player.whoAmI);
						p.DamageType = DamageClass.Generic;
					}
				}
			}

			// Appraiser's Monocle: hover the cursor over an enemy for a second to mark it.
			if (appraiserMonocle) {
				int under = -1;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && npc.Hitbox.Contains(Main.MouseWorld.ToPoint())) {
						under = npc.whoAmI;
						break;
					}
				}
				hoverTicks = under != -1 && under == hoverNPC ? hoverTicks + 1 : 0;
				hoverNPC = under;
				int mark = ModContent.BuffType<Appraised>();
				if (hoverTicks == 60 && !Main.npc[under].HasBuff(mark)) {
					foreach (NPC npc in Main.ActiveNPCs) {
						if (npc.HasBuff(mark)) {
							npc.RequestBuffRemoval(mark);
						}
					}
					Main.npc[under].AddBuff(mark, 600);
					SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.3f, Pitch = 0.8f }, Main.npc[under].Center);
				}
			}

			// Gyroscope: reversing direction at speed releases a spin slash.
			if (gyroCooldown > 0) {
				gyroCooldown--;
			}
			if (gyroscope) {
				if (System.Math.Abs(Player.velocity.X) > 4f) {
					int dir = System.Math.Sign(Player.velocity.X);
					if (lastFastDir != 0 && dir != lastFastDir && (int)Main.GameUpdateCount - lastFastTick < 20 && gyroCooldown <= 0) {
						gyroCooldown = 120;
						SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f }, Player.Center);
						Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("Gyroscope"), Player.Center, Vector2.Zero,
							ModContent.ProjectileType<ReverbShockwave>(), (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(120), 6f, Player.whoAmI);
						p.DamageType = DamageClass.Generic;
					}
					lastFastDir = dir;
					lastFastTick = (int)Main.GameUpdateCount;
				}
			}

			// Echo Ledger: every 5 seconds, 10% of the damage dealt strikes your last target again.
			if (echoLedger && ++ledgerTimer >= 300) {
				ledgerTimer = 0;
				NPC target = Player.GetModPlayer<WeaponStatePlayer>().RecentTarget;
				if (target != null && ledgerDamage > 0) {
					Projectile.NewProjectile(Player.GetSource_FromThis("EchoLedger"), target.Center, Vector2.Zero, ModContent.ProjectileType<PointStrike>(),
						System.Math.Max(1, ledgerDamage * 3 / 20), 0f, Player.whoAmI);
					for (int i = 0; i < 12; i++) {
						Dust.NewDustPerfect(target.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(4, 4), 0, default, 1f).noGravity = true;
					}
				}
				ledgerDamage = 0;
			}
			if (sparkCooldown > 0) {
				sparkCooldown--;
			}
		}

		private static int ClassIndex(DamageClass c) {
			if (c.CountsAsClass(DamageClass.Summon)) return 3;
			if (c.CountsAsClass(DamageClass.Magic)) return 2;
			if (c.CountsAsClass(DamageClass.Ranged)) return 1;
			if (c.CountsAsClass(DamageClass.Melee)) return 0;
			return -1;
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers);

		private void ModifyAnyHit(NPC target, ref NPC.HitModifiers modifiers) {
			if (thornheart && thornCharges > 0) {
				modifiers.SourceDamage *= 1.25f;
			}
			if (ambushReady) {
				ambushReady = false;
				idleTicks = 0;
				modifiers.SourceDamage *= 2.5f;
				modifiers.SetCrit();
			}
			if (appraiserMonocle && target.HasBuff<Appraised>()) {
				modifiers.SourceDamage *= 1.15f;
			}
		}

		private void Wave4OnHit(NPC target, NPC.HitInfo hit, int damageDone, Projectile proj, DamageClass damageClass) {
			bool helper = proj != null && (proj.type == ModContent.ProjectileType<PointStrike>() || proj.type == ModContent.ProjectileType<FriendlyPrismBolt>()
				|| proj.type == ModContent.ProjectileType<EchoStrike>() || proj.type == ModContent.ProjectileType<FriendlyAnt>() || proj.type == ModContent.ProjectileType<SoulBolt>());
			if (target.life <= 0) {
				if (antJar && !helper) {
					int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(12);
					for (int i = 0; i < 3; i++) {
						Projectile.NewProjectile(Player.GetSource_FromThis("AntJar"), target.Center, new Vector2(Main.rand.NextFloat(-3f, 3f), -3f),
							ModContent.ProjectileType<FriendlyAnt>(), damage, 0f, Player.whoAmI);
					}
				}
				if (graveLantern && souls.Count < 5 && Vector2.Distance(target.Center, Player.Center) < 400f) {
					souls.Add(20 * 60);
				}
			}
			if (helper) {
				return;
			}
			if (echoLedger) {
				ledgerDamage += damageDone;
			}
			if (refractingLens && proj != null && !proj.IsMinionOrSentryRelated && Main.rand.NextFloat() < 0.15f) {
				for (int i = 0; i < 2; i++) {
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("RefractingLens"), target.Center, Main.rand.NextVector2CircularEdge(11f, 11f),
						ModContent.ProjectileType<FriendlyPrismBolt>(), System.Math.Max(1, (int)(hit.SourceDamage * 0.4f)), 0f, Player.whoAmI, 0f, Main.rand.Next(3));
					p.DamageType = DamageClass.Generic;
				}
			}
			if (thornheart && thornCharges > 0) {
				thornCharges--;
				target.AddBuff(BuffID.Poisoned, 240);
				target.AddBuff(BuffID.Venom, 180);
			}
			if (polymathSpark) {
				int cls = ClassIndex(damageClass);
				if (cls != -1) {
					int now = (int)Main.GameUpdateCount;
					// Switching class: strike again for the full hit, and gain Polymath Focus.
					if (lastClass != -1 && cls != lastClass && now - lastClassTick < 180 && sparkCooldown <= 0) {
						sparkCooldown = 30;
						Projectile.NewProjectile(Player.GetSource_FromThis("PolymathSpark"), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
							System.Math.Max(1, hit.SourceDamage), 0f, Player.whoAmI, target.whoAmI);
						Player.AddBuff(ModContent.BuffType<PolymathFocus>(), 300);
						CombatText.NewText(Player.getRect(), new Color(255, 240, 150), "!", false, true);
					}
					lastClass = cls;
					lastClassTick = now;
					classTicks[cls] = now;
					// All four classes within 8 seconds: a burst for 300% of the hit.
					bool all = true;
					foreach (int t in classTicks) {
						all &= t > 0 && now - t < 480;
					}
					if (all && !Player.HasBuff<PolymathCooldown>()) {
						Player.AddBuff(ModContent.BuffType<PolymathCooldown>(), 480);
						W5.Burst(Player.GetSource_FromThis("PolymathSpark"), target.Center, 240f, System.Math.Max(1, hit.SourceDamage * 3), 6f, Player.whoAmI,
							W5Style.Lunar, DamageClass.Generic);
						System.Array.Clear(classTicks);
					}
				}
			}
		}

		// ---------------- Seedling Pouch ----------------
		private void SeedlingPouchTick() {
			bool still = Player.velocity.LengthSquared() < 0.01f && Player.itemAnimation == 0;
			stillTimer = seedlingPouch && still ? stillTimer + 1 : 0;
			int type = ModContent.ProjectileType<SaplingTurret>();
			if (stillTimer >= 90 && Player.ownedProjectileCounts[type] == 0) {
				stillTimer = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(12);
				Vector2 spot = Player.Bottom + new Vector2(-Player.direction * 30f, -16f);
				Projectile.NewProjectile(Player.GetSource_FromThis("SeedlingPouch"), spot, Vector2.Zero, type, damage, 1f, Player.whoAmI);
				SoundEngine.PlaySound(SoundID.Grass, spot);
			}
		}

		// ---------------- Tolling Charm ----------------
		private bool TollReady => tollingCharm && tollTimer >= TollingCharmCooldown;

		private void TollingCharmTick() {
			if (!tollingCharm) {
				tollTimer = 0;
				return;
			}
			if (tollTimer < TollingCharmCooldown) {
				tollTimer++;
				if (tollTimer == TollingCharmCooldown) {
					SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.3f, Pitch = 0.5f }, Player.Center);
				}
			}
			else if (Main.rand.NextBool(6)) {
				Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2CircularEdge(24f, 24f), DustID.Torch, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		// ---------------- Siren's Lullaby ----------------
		private void LullabyTick() {
			if (!sirensLullaby) {
				lullabyTimer = 0;
				return;
			}
			if (++lullabyTimer < LullabyCooldown) {
				return;
			}
			lullabyTimer = 0;
			SoundEngine.PlaySound(SoundID.Item26 with { Pitch = -0.5f, Volume = 0.6f }, Player.Center);
			for (int i = 0; i < 40; i++) {
				Vector2 dir = (MathHelper.TwoPi * i / 40f).ToRotationVector2();
				Dust.NewDustPerfect(Player.Center + dir * 20f, DustID.BlueFairy, dir * 7f, 100, default, 1f).noGravity = true;
			}
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.friendly && !npc.boss && npc.lifeMax > 5 && Vector2.Distance(npc.Center, Player.Center) < 400f) {
					npc.AddBuff(ModContent.BuffType<Lulled>(), 180);
				}
			}
		}

		// ---------------- Frostbite Spurs ----------------
		private void SpursTick() {
			if (!frostbiteSpurs || Player.velocity.Y != 0f || System.Math.Abs(Player.velocity.X) < 1f) {
				return;
			}
			if (++stepTimer >= 10) {
				stepTimer = 0;
				Projectile.NewProjectile(Player.GetSource_FromThis("FrostbiteSpurs"), Player.Bottom - new Vector2(0, 5), Vector2.Zero,
					ModContent.ProjectileType<FrostPatch>(), 0, 0f, Player.whoAmI);
			}
		}

		// ---------------- Comet Tail ----------------
		private void CometTick() {
			if (!cometTail || Player.velocity.Length() < 9f) {
				return;
			}
			if (++cometTimer >= 4) {
				cometTimer = 0;
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(45);
				Projectile.NewProjectile(Player.GetSource_FromThis("CometTail"), Player.Center, -Player.velocity * 0.1f,
					ModContent.ProjectileType<CometDust>(), damage, 2f, Player.whoAmI);
			}
		}

		// ---------------- Marginalia Bookmark / Fractured Self (shooting) ----------------
		private static bool CanEcho(Item item) {
			// Leave out summons, channelled weapons and anything drawn as a held projectile (spears, yoyos, rapiers, whips, boomerangs).
			return !item.DamageType.CountsAsClass(DamageClass.Summon) && !item.channel && !item.noUseGraphic && item.shoot > ProjectileID.None;
		}

		public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (!CanEcho(item)) {
				return true;
			}
			if (marginalia && ++marginaliaUses >= 4) {
				marginaliaUses = 0;
				echoes.Add(new PendingEcho { Due = tick + 18, Type = type, Velocity = velocity, Damage = damage / 2, Knockback = knockback });
			}
			if (fracturedSelf) {
				Vector2 cursor = Main.MouseWorld;
				Vector2 toCursor = cursor - position;
				if (toCursor.Length() > 700f) {
					toCursor = toCursor.SafeNormalize(Vector2.UnitX) * 700f;
				}
				Vector2 mirrored = cursor + toCursor;
				Vector2 mirroredVel = (cursor - mirrored).SafeNormalize(-Vector2.UnitX) * velocity.Length();
				Projectile.NewProjectile(source, mirrored, mirroredVel, type, (int)(damage * 0.3f), knockback * 0.5f, Player.whoAmI);
				for (int i = 0; i < 3; i++) {
					Dust.NewDustPerfect(mirrored, DustID.GemDiamond, Main.rand.NextVector2Circular(2, 2), 100, default, 0.8f).noGravity = true;
				}
			}
			return true;
		}

		private void MarginaliaTick() {
			for (int i = echoes.Count - 1; i >= 0; i--) {
				PendingEcho e = echoes[i];
				if (e.Due > tick) {
					continue;
				}
				echoes.RemoveAt(i);
				if (Player.dead) {
					continue;
				}
				Projectile.NewProjectile(Player.GetSource_FromThis("Marginalia"), Player.Center, e.Velocity, e.Type, e.Damage, e.Knockback, Player.whoAmI);
				for (int k = 0; k < 6; k++) {
					Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.PurpleTorch, 0, 0, 100, default, 0.9f).noGravity = true;
				}
			}
		}

		// ---------------- On-hit accessories ----------------
		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			OnAnyHit(target, hit, null);
			if (Player.whoAmI == Main.myPlayer) {
				Wave4OnHit(target, hit, damageDone, null, item.DamageType);
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			OnAnyHit(target, hit, proj);
			if (Player.whoAmI == Main.myPlayer) {
				Wave4OnHit(target, hit, damageDone, proj, proj.DamageType);
			}
		}

		private void OnAnyHit(NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			int shockwave = ModContent.ProjectileType<ReverbShockwave>();
			bool fromAccessory = proj != null && (proj.type == shockwave || proj.type == ModContent.ProjectileType<SeekerSpore>());

			if (deferredHourglass && deferredDamage > 0 && ++deferredHits >= 3) {
				deferredDamage = 0;
				CombatText.NewText(Player.getRect(), new Color(160, 220, 255), Language.GetTextValue("Mods.NotOriginal.Misc.Forgiven"));
			}

			if (mycelialLocket && target.life <= 0 && !fromAccessory) {
				int damage = (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(25) + hit.SourceDamage / 4;
				Projectile.NewProjectile(Player.GetSource_FromThis("MycelialLocket"), target.Center, Main.rand.NextVector2CircularEdge(4f, 4f),
					ModContent.ProjectileType<SeekerSpore>(), damage, 1f, Player.whoAmI);
			}

			if (fromAccessory) {
				return;
			}

			if (TollReady) {
				tollTimer = 0;
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f }, target.Center);
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("TollingCharm"), target.Center, Vector2.Zero, shockwave,
					System.Math.Max(20, (int)(hit.SourceDamage * 0.4f)), 4f, Player.whoAmI);
				p.DamageType = DamageClass.Generic;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, target.Center) < 170f) {
						npc.AddBuff(ModContent.BuffType<Dazed>(), 90);
					}
				}
			}

			if (tuningFork) {
				if (target.whoAmI == forkTarget) {
					forkStreak++;
				}
				else {
					forkTarget = target.whoAmI;
					forkStreak = 1;
				}
				if (forkStreak >= 4) {
					forkStreak = 0;
					SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.3f }, target.Center);
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("TuningFork"), target.Center, Vector2.Zero, shockwave,
						System.Math.Max(10, (int)(hit.SourceDamage * 0.75f)), 3f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
				}
			}
		}

		// ---------------- Deferred Hourglass ----------------
		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (deferredHourglass) {
				modifiers.FinalDamage *= 0.5f;
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (thornheart) {
				thornCharges = 5;
			}
			if (pressureValve) {
				pressure += info.Damage;
				if (pressure >= 120) {
					pressure = 0;
					SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.5f }, Player.Center);
					for (int i = 0; i < 30; i++) {
						Dust.NewDustPerfect(Player.Center, DustID.Smoke, Main.rand.NextVector2Circular(8, 8), 100, default, 1.6f).noGravity = true;
					}
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis("PressureValve"), Player.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(100), 8f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
				}
			}
			if (!deferredHourglass) {
				return;
			}
			// The half we skipped is owed in 3 seconds.
			deferredDamage += info.Damage;
			deferredTimer = 180;
			deferredHits = 0;
		}

		private void DeferredTick() {
			if (deferredDamage <= 0) {
				return;
			}
			if (Main.rand.NextBool(5)) {
				Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.GoldFlame, 0, -1f, 150, default, 0.8f).noGravity = true;
			}
			if (--deferredTimer > 0) {
				return;
			}
			int owed = deferredDamage;
			deferredDamage = 0;
			CombatText.NewText(Player.getRect(), CombatText.DamagedFriendly, owed);
			Player.statLife -= owed;
			if (Player.statLife <= 0) {
				Player.statLife = 0;
				Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromKey("Mods.NotOriginal.Misc.DeferredDeath", Player.name)), owed, 0);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient) {
				NetMessage.SendData(MessageID.PlayerLifeMana, -1, -1, null, Player.whoAmI);
			}
		}
	}
}
