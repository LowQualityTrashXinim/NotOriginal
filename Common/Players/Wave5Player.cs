using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Wave 5: weapon state, the five potions and the twenty accessories. See docs/DESIGN.md (Wave 5).
	/// Everything here runs on the owning player's client unless noted.
	/// </summary>
	public class Wave5Player : ModPlayer
	{
		// ---------------------------------------------------------------- potions
		public bool breadcrumb;
		public bool shroud;
		public bool overkill;
		public bool ripple;
		public bool rewind;

		// ---------------------------------------------------------------- accessories
		public bool tinderBox;
		public bool magpie;
		public bool bouncecap;
		public bool hunterSnare;
		public bool chainlink;
		public bool executionScroll;
		public bool boneRattle;
		public bool duelist;
		public bool lampOil;
		public bool frozenTear;
		public bool retribution;
		public bool puppeteer;
		public bool errata;
		public bool meteorAnklet;
		public bool watcherEye;
		public bool abacus;
		public bool eventHorizon;
		public bool twinSoul;
		public bool mimicMask;
		public bool pointOfOrigin;
		/// <summary>Set by the Encased buff (Frozen Tear).</summary>
		public bool encased;

		// ---------------------------------------------------------------- weapon state
		public float splitterCharge;
		private uint splitterLastSwing;
		public int lungeTimer;
		public int forgeHeat;
		public int inkSwings;
		public int woodpeckerTarget = -1;
		public int woodpeckerStacks;
		public float kaleidoAngle;
		public int typeCount;
		public uint overtureLastShot;
		private readonly List<(Vector2 pos, uint time)> genesisPoints = new List<(Vector2, uint)>();

		private struct PendingRecall
		{
			public uint Due;
			public int Type;
			public Vector2 Position;
			public Vector2 Velocity;
			public int Damage;
			public float Knockback;
		}

		private readonly List<PendingRecall> recalls = new List<PendingRecall>();

		// ---------------------------------------------------------------- internal state
		public const int HistoryLength = 300;
		private readonly Vector2[] history = new Vector2[HistoryLength];
		private int historyIndex;
		private int historyCount;

		private Vector2 lastCrumb;
		private int stillTicks;
		public bool Shrouded => shroud && stillTicks >= 60;
		private int overkillStored;
		private int lifeBeforeHit;
		private int rippleCooldown;

		private int snareCooldown;
		private int linkA = -1;
		private int linkB = -1;
		private int linkCooldown;
		private int boneCooldown;
		private uint lastUseTick;
		private int parryCooldown;
		private int oilCooldown;
		private int tearCooldown;
		private int retributionStored;
		private uint retributionTick;
		private int magpieCooldown;
		private int bounceCooldown;
		public int errataCooldown;
		private int abacusCount;
		private int originCooldown;
		private int lastAttacker = -1;
		private uint lastAttackerTick;
		private readonly HashSet<int> lastDebuffs = new HashSet<int>();

		private static HashSet<int> effectProjectiles;

		/// <summary>Projectiles made by these effects don't trigger on-hit accessories again.</summary>
		public static bool IsEffectProjectile(Projectile proj) {
			effectProjectiles ??= new HashSet<int> {
				ModContent.ProjectileType<W5Burst>(), ModContent.ProjectileType<W5Beam>(), ModContent.ProjectileType<EchoStrike>(),
				ModContent.ProjectileType<CoinShard>(), ModContent.ProjectileType<BoneHand>(), ModContent.ProjectileType<SlamTracker>(),
				ModContent.ProjectileType<PuppetGhost>(), ModContent.ProjectileType<WatcherBolt>(), ModContent.ProjectileType<TwinShadow>(),
			};
			return proj != null && effectProjectiles.Contains(proj.type);
		}

		public override void ResetEffects() {
			breadcrumb = shroud = overkill = ripple = rewind = false;
			tinderBox = magpie = bouncecap = hunterSnare = chainlink = executionScroll = boneRattle = duelist = lampOil = false;
			frozenTear = retribution = puppeteer = errata = meteorAnklet = watcherEye = abacus = eventHorizon = twinSoul = false;
			mimicMask = pointOfOrigin = encased = false;
		}

		public override void OnEnterWorld() {
			historyCount = 0;
			recalls.Clear();
			genesisPoints.Clear();
		}

		// ---------------------------------------------------------------- history
		/// <summary>Top-left position of the player <paramref name="ticksAgo"/> ticks ago (or as far back as is known).</summary>
		public Vector2 PositionAgo(int ticksAgo) {
			if (historyCount == 0) {
				return Player.position;
			}
			ticksAgo = Math.Min(ticksAgo, historyCount - 1);
			int i = ((historyIndex - 1 - ticksAgo) % HistoryLength + HistoryLength) % HistoryLength;
			return history[i];
		}

		public Vector2 CenterAgo(int ticksAgo) => PositionAgo(ticksAgo) + Player.Size / 2f;

		// ---------------------------------------------------------------- weapon helpers
		/// <summary>Heartwood Splitter: called when a swing starts. Charge builds over 2 s of not swinging.</summary>
		public void StartSplitterSwing(int useAnimation) {
			uint now = Main.GameUpdateCount;
			float idle = splitterLastSwing == 0 ? 120 : now - splitterLastSwing - useAnimation;
			splitterCharge = MathHelper.Clamp(idle / 120f, 0f, 1f);
			splitterLastSwing = now;
		}

		public float SplitterReadiness(int useAnimation) {
			float idle = splitterLastSwing == 0 ? 120 : Main.GameUpdateCount - splitterLastSwing - useAnimation;
			return MathHelper.Clamp(idle / 120f, 0f, 1f);
		}

		/// <summary>Genesis: adds a point. Returns the three points when a triangle is complete.</summary>
		public Vector2[] AddGenesisPoint(Vector2 point) {
			uint now = Main.GameUpdateCount;
			genesisPoints.RemoveAll(p => now - p.time > 360);
			genesisPoints.Add((point, now));
			if (genesisPoints.Count < 3) {
				return null;
			}
			Vector2[] tri = { genesisPoints[0].pos, genesisPoints[1].pos, genesisPoints[2].pos };
			genesisPoints.Clear();
			return tri;
		}

		public void QueueRecall(int type, Vector2 position, Vector2 velocity, int damage, float knockback) {
			recalls.Add(new PendingRecall { Due = Main.GameUpdateCount + 60, Type = type, Position = position, Velocity = velocity, Damage = damage, Knockback = knockback });
		}

		// ---------------------------------------------------------------- per tick
		public override void PostUpdateEquips() {
			if (Shrouded) {
				Player.invis = true;
				foreach (NPC npc in Main.ActiveNPCs) {
					if (!npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type]) {
						Player.npcTypeNoAggro[npc.type] = true;
					}
				}
			}
		}

		public override bool CanUseItem(Item item) {
			if (item.damage > 0) {
				lastUseTick = Main.GameUpdateCount;
			}
			stillTicks = 0;
			return true;
		}

		public override void PostUpdate() {
			history[historyIndex] = Player.position;
			historyIndex = (historyIndex + 1) % HistoryLength;
			historyCount = Math.Min(historyCount + 1, HistoryLength);

			if (lungeTimer > 0) lungeTimer--;
			if (rippleCooldown > 0) rippleCooldown--;
			if (snareCooldown > 0) snareCooldown--;
			if (linkCooldown > 0) linkCooldown--;
			if (boneCooldown > 0) boneCooldown--;
			if (parryCooldown > 0) parryCooldown--;
			if (oilCooldown > 0) oilCooldown--;
			if (tearCooldown > 0) tearCooldown--;
			if (magpieCooldown > 0) magpieCooldown--;
			if (bounceCooldown > 0) bounceCooldown--;
			if (errataCooldown > 0) errataCooldown--;
			if (originCooldown > 0) originCooldown--;

			// Shroud: stand still (and don't attack) for a second. Runs on every machine, because the server picks NPC targets.
			if (shroud && Player.velocity.LengthSquared() < 0.01f && Player.itemAnimation == 0) {
				stillTicks++;
				if (stillTicks == 60 && Player.whoAmI == Main.myPlayer) {
					SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.4f, Pitch = -0.5f }, Player.Center);
				}
			}
			else {
				stillTicks = 0;
			}

			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			IEntitySource src = Player.GetSource_FromThis();

			// Recall Scepter replays.
			for (int i = recalls.Count - 1; i >= 0; i--) {
				if (Main.GameUpdateCount >= recalls[i].Due) {
					PendingRecall r = recalls[i];
					recalls.RemoveAt(i);
					Projectile p = Projectile.NewProjectileDirect(src, r.Position, r.Velocity, r.Type, r.Damage, r.Knockback, Player.whoAmI, 1f);
					p.alpha = 90;
					for (int k = 0; k < 8; k++) {
						Dust.NewDustPerfect(r.Position, DustID.IceTorch, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.2f).noGravity = true;
					}
				}
			}

			if (breadcrumb && Vector2.Distance(Player.Center, lastCrumb) > 64f) {
				lastCrumb = Player.Center;
				SpawnBreadcrumb(src);
			}

			if (watcherEye && Player.ownedProjectileCounts[ModContent.ProjectileType<WatcherEye>()] == 0) {
				Projectile.NewProjectile(src, Player.Center, Vector2.Zero, ModContent.ProjectileType<WatcherEye>(), 90, 0f, Player.whoAmI);
			}
			if (twinSoul && Player.ownedProjectileCounts[ModContent.ProjectileType<TwinShadow>()] == 0) {
				Projectile.NewProjectile(src, Player.Center, Vector2.Zero, ModContent.ProjectileType<TwinShadow>(), 90, 2f, Player.whoAmI);
			}

			if (eventHorizon) {
				foreach (Projectile proj in Main.ActiveProjectiles) {
					if (proj.hostile && !proj.friendly && proj.damage > 0 && Vector2.DistanceSquared(proj.Center, Player.Center) < 170f * 170f) {
						proj.position -= proj.velocity * 0.6f;
						if (Main.rand.NextBool(8)) {
							Dust.NewDustPerfect(proj.Center, DustID.PurpleTorch, Vector2.Zero, 100, default, 0.9f).noGravity = true;
						}
					}
				}
			}

			if (chainlink && Main.GameUpdateCount % 5 == 0 && ValidLink(linkA) && ValidLink(linkB)) {
				Vector2 a = Main.npc[linkA].Center;
				Vector2 b = Main.npc[linkB].Center;
				Dust.NewDustPerfect(Vector2.Lerp(a, b, Main.rand.NextFloat()), DustID.Silver, Vector2.Zero, 100, default, 0.8f).noGravity = true;
			}

			if (pointOfOrigin && Main.GameUpdateCount % 4 == 0) {
				Dust.NewDustPerfect(CenterAgo(HistoryLength - 1), DustID.GoldFlame, Vector2.Zero, 100, default, 1f).noGravity = true;
			}

			if (mimicMask) {
				MimicTick();
			}
			else {
				lastDebuffs.Clear();
			}
		}

		private void SpawnBreadcrumb(IEntitySource src) {
			int type = ModContent.ProjectileType<Breadcrumb>();
			if (Player.ownedProjectileCounts[type] >= 120) {
				Projectile oldest = null;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == Player.whoAmI && (oldest == null || p.timeLeft < oldest.timeLeft)) {
						oldest = p;
					}
				}
				oldest?.Kill();
			}
			Projectile.NewProjectile(src, Player.Bottom - new Vector2(0, 6), Vector2.Zero, type, 0, 0f, Player.whoAmI);
		}

		private static bool ValidLink(int i) => i >= 0 && i < Main.maxNPCs && Main.npc[i].active && Main.npc[i].CanBeChasedBy();

		private void MimicTick() {
			HashSet<int> now = new HashSet<int>();
			for (int i = 0; i < Player.MaxBuffs; i++) {
				int type = Player.buffType[i];
				if (type <= 0 || !Main.debuff[type] || Player.buffTime[i] <= 0 || MimicIgnores(type)) {
					continue;
				}
				now.Add(type);
				if (lastDebuffs.Contains(type)) {
					continue;
				}
				NPC source = null;
				if (lastAttacker >= 0 && Main.GameUpdateCount - lastAttackerTick < 60 && Main.npc[lastAttacker].active && !Main.npc[lastAttacker].friendly) {
					source = Main.npc[lastAttacker];
				}
				source ??= TargetingHelper.ClosestTarget(Player.Center, 700f);
				// Halve it on you, and give it back for twice as long.
				Player.buffTime[i] = Math.Max(1, Player.buffTime[i] / 2);
				if (source != null) {
					source.AddBuff(type, Math.Min(Player.buffTime[i] * 4, 1200));
					for (int k = 0; k < 10; k++) {
						Dust.NewDustPerfect(Vector2.Lerp(Player.Center, source.Center, k / 10f), DustID.PinkTorch, Vector2.Zero, 100, default, 1f).noGravity = true;
					}
				}
			}
			lastDebuffs.Clear();
			lastDebuffs.UnionWith(now);
		}

		private static bool HasDebuff(NPC npc) {
			for (int i = 0; i < NPC.maxBuffs; i++) {
				if (npc.buffType[i] > 0 && npc.buffTime[i] > 0 && Main.debuff[npc.buffType[i]]) {
					return true;
				}
			}
			return false;
		}

		private bool MimicIgnores(int type) {
			if (type == BuffID.PotionSickness || type == BuffID.ManaSickness || type == BuffID.ChaosState || BuffID.Sets.NurseCannotRemoveDebuff[type]) {
				return true;
			}
			ModBuff modBuff = BuffLoader.GetBuff(type);
			return modBuff != null && modBuff.Mod == Mod;
		}

		// ---------------------------------------------------------------- hits dealt
		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers, null);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => ModifyAnyHit(target, ref modifiers, proj);

		private void ModifyAnyHit(NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			lifeBeforeHit = target.life;
			if (mimicMask && HasDebuff(target)) {
				modifiers.SourceDamage *= 1.1f;
			}
			if (IsEffectProjectile(proj)) {
				return;
			}
			if (executionScroll && !target.boss && !NPCID.Sets.ShouldBeCountedAsBoss[target.type] && target.CanBeChasedBy() && !target.immortal
				&& target.life <= target.lifeMax * 0.08f) {
				modifiers.SetInstantKill();
			}
			if (retribution && retributionStored > 0 && Main.GameUpdateCount - retributionTick <= 180) {
				modifiers.FlatBonusDamage += retributionStored * 2;
				retributionStored = 0;
				for (int i = 0; i < 12; i++) {
					Dust.NewDustPerfect(target.Center, DustID.Electric, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.1f).noGravity = true;
				}
			}
			if (overkill && overkillStored > 0) {
				modifiers.FlatBonusDamage += overkillStored;
				overkillStored = 0;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, hit, null);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) => OnAnyHit(target, hit, proj);

		private void OnAnyHit(NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Player.whoAmI != Main.myPlayer || IsEffectProjectile(proj) || target.friendly) {
				return;
			}
			IEntitySource src = proj != null ? proj.GetSource_FromThis() : Player.GetSource_FromThis();
			bool killed = target.life <= 0;

			if (overkill && killed) {
				overkillStored = Math.Min(1000, overkillStored + Math.Max(0, hit.Damage - lifeBeforeHit));
			}
			if (tinderBox) {
				Wave5NPC g = target.GetGlobalNPC<Wave5NPC>();
				if (!g.tinderedByMe) {
					g.tinderedByMe = true;
					target.AddBuff(BuffID.OnFire, 360);
				}
			}
			if (ripple && rippleCooldown <= 0 && hit.Damage >= 4) {
				rippleCooldown = 6;
				W5.Burst(src, target.Center, 80f, (int)(hit.Damage * 0.15f), 0f, Player.whoAmI, W5Style.Water, DamageClass.Generic, target.whoAmI);
			}
			if (chainlink) {
				if (target.whoAmI != linkA) {
					linkB = linkA;
					linkA = target.whoAmI;
				}
				if (linkCooldown <= 0 && ValidLink(linkB) && linkB != target.whoAmI) {
					linkCooldown = 6;
					Projectile p = Projectile.NewProjectileDirect(src, Main.npc[linkB].Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
						Math.Max(1, (int)(hit.Damage * 0.2f)), 0f, Player.whoAmI, linkB);
					p.DamageType = DamageClass.Generic;
				}
			}
			if (lampOil && oilCooldown <= 0 && (target.onFire || target.onFire2 || target.onFire3 || target.shadowFlame || target.daybreak)) {
				oilCooldown = 30;
				W5.Burst(src, target.Center, 70f, Math.Max(8, (int)(hit.Damage * 0.6f)), 2f, Player.whoAmI, W5Style.Fire, DamageClass.Generic);
			}
			if (meteorAnklet && Player.Bottom.Y < target.Top.Y && !target.boss && target.knockBackResist > 0f && !target.HasBuff<Slammed>()) {
				target.AddBuff(ModContent.BuffType<Slammed>(), 90);
				Projectile.NewProjectile(src, target.Center, Vector2.Zero, ModContent.ProjectileType<SlamTracker>(), Math.Max(20, hit.Damage), 0f, Player.whoAmI, target.whoAmI);
			}
			if (abacus && ++abacusCount >= 50) {
				abacusCount = 0;
				Vector2 top = target.Center - new Vector2(0, 700);
				W5.Beam(src, top, target.Center + new Vector2(0, 120), 600, Player.whoAmI, W5Style.Lunar, DamageClass.Generic, 30);
				SoundEngine.PlaySound(SoundID.Item122, target.Center);
			}
			if (pointOfOrigin && originCooldown <= 0) {
				originCooldown = 12;
				W5.Beam(src, CenterAgo(HistoryLength - 1), target.Center, Math.Max(10, hit.Damage / 4), Player.whoAmI, W5Style.Light, DamageClass.Generic);
			}
			if (killed) {
				if (boneRattle && boneCooldown <= 0) {
					NPC next = W5.ClosestExcept(target.Center, 450f, target.whoAmI);
					if (next != null) {
						boneCooldown = 30;
						Projectile.NewProjectile(src, next.Bottom + new Vector2(0, 40), new Vector2(0, -7f), ModContent.ProjectileType<BoneHand>(),
							Math.Max(30, hit.Damage), 8f, Player.whoAmI);
					}
				}
				if (puppeteer && !target.boss && !NPCID.Sets.ShouldBeCountedAsBoss[target.type] && Main.rand.NextBool(3)
					&& Player.ownedProjectileCounts[ModContent.ProjectileType<PuppetGhost>()] < 3) {
					int dmg = Math.Clamp(target.defDamage * 2, 10, 250);
					Projectile.NewProjectile(src, target.Center, Vector2.Zero, ModContent.ProjectileType<PuppetGhost>(), dmg, 2f, Player.whoAmI, target.type);
				}
			}
		}

		/// <summary>Magpie Feather: called from <see cref="Wave5GlobalItem"/> when this player picks up coins.</summary>
		public void PickedUpCoins(int coinType) {
			if (!magpie || magpieCooldown > 0 || Player.whoAmI != Main.myPlayer) {
				return;
			}
			int tier = coinType switch {
				ItemID.CopperCoin => 1,
				ItemID.SilverCoin => 2,
				ItemID.GoldCoin => 3,
				_ => 4,
			};
			magpieCooldown = 15;
			int damage = new[] { 0, 6, 10, 18, 30 }[tier];
			for (int i = 0; i < tier; i++) {
				NPC target = TargetingHelper.ClosestTarget(Player.Center, 500f);
				Vector2 dir = target != null ? (target.Center - Player.Center).SafeNormalize(Vector2.UnitX) : Main.rand.NextVector2Unit();
				Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, dir.RotatedByRandom(0.35f) * 12f, ModContent.ProjectileType<CoinShard>(),
					damage, 1f, Player.whoAmI, tier);
			}
		}

		// ---------------------------------------------------------------- hits taken
		public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot) {
			if (bouncecap && bounceCooldown <= 0 && Player.velocity.Y > 1f && Player.Bottom.Y <= npc.Top.Y + 14f && !npc.friendly) {
				bounceCooldown = 10;
				if (Player.whoAmI == Main.myPlayer) {
					int damage = 20 + (int)(Player.velocity.Y * 2f);
					Player.ApplyDamageToNPC(npc, damage, 3f, Player.direction, false);
					Player.velocity.Y = Player.controlJump ? -12f : -9f;
					Player.immune = true;
					Player.immuneTime = Math.Max(Player.immuneTime, 12);
					SoundEngine.PlaySound(SoundID.Item56 with { Pitch = 0.3f }, Player.Bottom);
					for (int i = 0; i < 8; i++) {
						Dust.NewDustPerfect(Player.Bottom, DustID.GlowingMushroom, new Vector2(Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-2, 0)), 100, default, 1.2f).noGravity = true;
					}
				}
				return false;
			}
			if (duelist && parryCooldown <= 0 && Main.GameUpdateCount - lastUseTick <= 12 && !npc.friendly && npc.damage > 0) {
				parryCooldown = 240;
				if (Player.whoAmI == Main.myPlayer) {
					Player.immune = true;
					Player.immuneTime = Math.Max(Player.immuneTime, 30);
					W5.Burst(Player.GetSource_FromThis(), npc.Center, 50f, Math.Max(30, npc.damage * 2), 6f, Player.whoAmI, W5Style.Steel, DamageClass.Generic);
					CombatText.NewText(Player.Hitbox, new Color(220, 225, 240), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Misc.Parry"));
				}
				return false;
			}
			return true;
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			lastAttacker = npc.whoAmI;
			lastAttackerTick = Main.GameUpdateCount;
			if (hunterSnare && snareCooldown <= 0 && !npc.boss && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type] && Player.whoAmI == Main.myPlayer) {
				snareCooldown = 600;
				npc.AddBuff(ModContent.BuffType<Snared>(), 120);
				SoundEngine.PlaySound(SoundID.Item153 with { Volume = 0.6f }, npc.Center);
			}
		}

		public override bool FreeDodge(Player.HurtInfo info) => encased;

		public override void PostHurt(Player.HurtInfo info) {
			if (Player.whoAmI != Main.myPlayer) {
				return;
			}
			if (retribution) {
				retributionStored = Math.Min(400, retributionStored + info.Damage);
				retributionTick = Main.GameUpdateCount;
			}
			if (frozenTear && tearCooldown <= 0 && info.Damage >= Player.statLifeMax2 * 0.1f && !Player.dead) {
				tearCooldown = 20 * 60;
				Player.AddBuff(ModContent.BuffType<Encased>(), 60);
				SoundEngine.PlaySound(SoundID.Item30, Player.Center);
				for (int i = 0; i < 10; i++) {
					Vector2 v = (MathHelper.TwoPi * i / 10f).ToRotationVector2() * 9f;
					Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), Player.Center, v, ModContent.ProjectileType<FriendlyIceShard>(), 40, 2f, Player.whoAmI);
					p.DamageType = DamageClass.Generic;
				}
			}
			if (rewind && !Player.dead && !Player.HasBuff<RewindCooldown>() && Player.statLife < Player.statLifeMax2 * 0.3f) {
				Player.AddBuff(ModContent.BuffType<RewindCooldown>(), 45 * 60);
				Vector2 target = PositionAgo(180);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(Vector2.Lerp(Player.Center, target + Player.Size / 2f, i / 20f), DustID.GoldFlame, Vector2.Zero, 100, default, 1.2f).noGravity = true;
				}
				Player.Teleport(target, TeleportationStyleID.TeleportationPotion);
				if (Main.netMode == NetmodeID.MultiplayerClient) {
					NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Player.whoAmI, target.X, target.Y, TeleportationStyleID.TeleportationPotion);
				}
				SoundEngine.PlaySound(SoundID.Item6, Player.Center);
			}
		}
	}
}
