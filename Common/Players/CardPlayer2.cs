using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.Players
{
	/// <summary>Second spell card set: delayed actions, rewind history, meta flags and the newer timed effects.</summary>
	public partial class CardPlayer
	{
		// ---- delayed actions (run for the owner only)
		readonly List<(int at, Action act)> delayed = new List<(int, Action)>();
		int clock;

		/// <summary>Runs an action after the given number of ticks (lost on death).</summary>
		public void Delay(int ticks, Action act) => delayed.Add((clock + Math.Max(1, ticks), act));

		// ---- rewind history: where you were and how much life you had, for the last 3s
		readonly Vector2[] pastPos = new Vector2[180];
		readonly int[] pastLife = new int[180];
		public Vector2 PositionAgo => pastPos[(clock + 1) % 180];
		public int LifeAgo => pastLife[(clock + 1) % 180];

		// ---- meta flags for the next card
		public bool quickdraw, doubleCast, amplify;

		// ---- state for the newer effects
		public int hardening, starcallerHits, retribution, martyrStored, reckoningStored, banner, soulLinkTarget = -1, jinxTarget = -1;
		public float painPool;
		int trailTimer;

		void UpdateMore() {
			if (banner > 0) {
				banner--;
				Player.GetDamage(DamageClass.Generic) += 0.2f;
				Player.GetCritChance(DamageClass.Generic) += 10;
			}
			if (Has(CardFx.Rally)) Player.GetDamage(DamageClass.Summon) += 0.3f;
			if (Has(CardFx.GlassArmor)) Player.statDefense += 30;
			if (Has(CardFx.Vigor)) Player.statLifeMax2 += Player.statLifeMax2 / 5;
			if (Has(CardFx.Hardening)) Player.statDefense += hardening;
			else hardening = 0;
			if (Has(CardFx.Retribution)) Player.GetDamage(DamageClass.Generic) += 0.05f * retribution;
			else retribution = 0;
			if (Has(CardFx.LastResort)) {
				float missing = 1f - Player.statLife / (float)Player.statLifeMax2;
				Player.GetDamage(DamageClass.Generic) += missing * 0.5f;
			}
			if (Has(CardFx.Bubble)) {
				Player.noFallDmg = true;
				Player.gills = true;
				Player.gravity *= 0.2f;
				Player.maxFallSpeed = 1f;
			}
		}

		public override void PostUpdate() {
			clock++;
			pastPos[clock % 180] = Player.Center;
			pastLife[clock % 180] = Player.statLife;
			for (int i = delayed.Count - 1; i >= 0; i--) {
				if (delayed[i].at <= clock) {
					Action a = delayed[i].act;
					delayed.RemoveAt(i);
					if (Player.whoAmI == Main.myPlayer && !Player.dead) {
						a();
					}
				}
			}
			// Delay Pain: pooled damage drains over 3s.
			if (painPool > 0f && Player.whoAmI == Main.myPlayer) {
				float take = Math.Max(0.5f, painPool / 180f);
				painPool -= take;
				Player.statLife -= (int)Math.Ceiling(take);
				if (Player.statLife <= 0) {
					painPool = 0f;
					Player.KillMe(PlayerDeathReason.ByOther(0), 1, 0);
				}
			}
			// Comet Trail
			if (Has(CardFx.Trail) && Player.whoAmI == Main.myPlayer && ++trailTimer >= 8 && Player.velocity.Length() > 2f) {
				trailTimer = 0;
				W5.Burst(Player.GetSource_Misc("SpellCard"), Player.Center, 40f, power[(int)CardFx.Trail], 1f, Player.whoAmI, W5Style.Fire, DamageClass.Generic);
			}
			// Mirror: enemy projectiles that come within 4 tiles are turned around and made yours.
			if (Has(CardFx.Reflect)) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.hostile && p.damage > 0 && p.DistanceSQ(Player.Center) < 64f * 64f) {
						p.hostile = false;
						p.friendly = true;
						p.owner = Player.whoAmI;
						p.velocity = -p.velocity;
						p.damage *= 2;
						p.netUpdate = true;
					}
				}
			}
			// Pocket Bank: keep the piggy bank open where you stand.
			if (Has(CardFx.PocketBank) && Player.whoAmI == Main.myPlayer && Player.chest == -2) {
				Point tile = Player.Center.ToTileCoordinates();
				Player.chestX = tile.X;
				Player.chestY = tile.Y;
			}
			if (Has(CardFx.Martyr) == false && martyrStored > 0 && Player.whoAmI == Main.myPlayer) {
				W5.Burst(Player.GetSource_Misc("SpellCard"), Player.Center, 160f, martyrStored * 3, 8f, Player.whoAmI, W5Style.Void, DamageClass.Generic);
				martyrStored = 0;
			}
			if (Has(CardFx.Reckoning) == false && reckoningStored > 0 && Player.whoAmI == Main.myPlayer) {
				W5.Burst(Player.GetSource_Misc("SpellCard"), Player.Center, 192f, reckoningStored / 4, 6f, Player.whoAmI, W5Style.Light, DamageClass.Generic);
				reckoningStored = 0;
			}
		}

		void ModifyMore(NPC target, ref NPC.HitModifiers modifiers) {
			if (Has(CardFx.KeenEdge)) {
				modifiers.CritDamage += 0.5f;
			}
		}

		void OnHitMore(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Has(CardFx.Reckoning)) reckoningStored += damageDone;
			if (Has(CardFx.Hardening)) hardening = Math.Min(20, hardening + 1);
			if (Has(CardFx.ManaLeech) && Player.statMana < Player.statManaMax2) {
				Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 2);
			}
			if (Has(CardFx.Sunder)) {
				target.GetGlobalNPC<Systems.CardNPC>().AddSunder(target);
			}
			if (Has(CardFx.Materialize) && Main.rand.NextBool(15) && Player.whoAmI == Main.myPlayer) {
				Item.NewItem(Player.GetSource_OnHit(target), target.Hitbox, Main.rand.NextBool() ? ItemID.Heart : ItemID.Star);
			}
			if (Has(CardFx.Starcaller) && starcallerHits > 0 && Player.whoAmI == Main.myPlayer) {
				if (--starcallerHits <= 0) {
					timer[(int)CardFx.Starcaller] = 0;
				}
				Vector2 from = target.Center + new Vector2(Main.rand.NextFloat(-60f, 60f), -500f);
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_Misc("SpellCard"), from, (target.Center - from).SafeNormalize(Vector2.UnitY) * 18f,
					ModContent.ProjectileType<Content.Projectiles.CardBolt>(), power[(int)CardFx.Starcaller], 2f, Player.whoAmI, (int)W5Style.Star, 0, 48f);
				p.tileCollide = false;
				p.timeLeft = (int)(Vector2.Distance(from, target.Center) / 18f) + 1;
			}
			if (Has(CardFx.Haunt) && target.life <= 0 && Player.whoAmI == Main.myPlayer) {
				Projectile sp = Projectile.NewProjectileDirect(Player.GetSource_Misc("SpellCard"), target.Center, Main.rand.NextVector2CircularEdge(4f, 4f),
					ModContent.ProjectileType<Content.Projectiles.CardSpirit>(), power[(int)CardFx.Haunt], 2f, Player.whoAmI, (int)W5Style.Void);
				sp.timeLeft = 300;
			}
			if (Has(CardFx.Cleave) && Player.whoAmI == Main.myPlayer && hit.Damage > 1) {
				int n = 0;
				foreach (NPC other in Main.ActiveNPCs) {
					if (other.whoAmI != target.whoAmI && other.CanBeChasedBy() && other.Distance(target.Center) < 64f) {
						Player.ApplyDamageToNPC(other, System.Math.Max(1, hit.Damage / 4), 0f, 0, false);
						if (++n >= 3) break;
					}
				}
			}
			if (Has(CardFx.SoulHarvest) && target.life <= 0) {
				Player.Heal(Math.Max(1, Player.statLifeMax2 * 3 / 100));
			}
		}

		void HurtMore(ref Player.HurtModifiers modifiers) {
			if (Has(CardFx.GuardianAngel) || Has(CardFx.DelayPain) || Has(CardFx.SoulLink)) {
				modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => {
					if (Has(CardFx.SoulLink) && soulLinkTarget >= 0 && Main.npc[soulLinkTarget].active && info.Damage > 1) {
						int half = info.Damage / 2;
						info.Damage -= half;
						if (Player.whoAmI == Main.myPlayer) {
							Player.ApplyDamageToNPC(Main.npc[soulLinkTarget], half * 2, 0f, 0, false);
						}
					}
					if (Has(CardFx.GuardianAngel)) {
						info.Damage = Math.Min(info.Damage, Math.Max(1, Player.statLifeMax2 * 3 / 10));
					}
					if (Has(CardFx.DelayPain) && info.Damage > 1) {
						painPool += info.Damage - 1;
						info.Damage = 1;
					}
				};
			}
		}

		void OnHurtMore(Player.HurtInfo info) {
			if (Has(CardFx.GlassArmor)) {
				timer[(int)CardFx.GlassArmor] = 0;
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Shatter, Player.Center);
			}
			if (Has(CardFx.Martyr)) martyrStored += info.Damage;
			if (Has(CardFx.Retribution)) retribution = Math.Min(6, retribution + 1);
		}
	}
}
