using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;

namespace NotOriginal.Common.Players
{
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
			bool holdingDuelist = Player.HeldItem.type == ModContent.ItemType<DuelistsLongbow>();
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
			if (Player.whoAmI == Main.myPlayer && Player.HeldItem.ModItem is Riposte) {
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
