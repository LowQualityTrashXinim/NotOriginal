using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Items.SpellCards.Gear;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>Spell card accessories: spell card hits, weapon hits, kills, dodges and hurts.</summary>
	public partial class SpellGearPlayer
	{
		// ------------------------------------------------------------------ spell card hits

		/// <summary>Damage changes for a spell card hit (projectile or direct).</summary>
		public void ModifyCardHit(NPC n, ref NPC.HitModifiers m, int rarity) {
			float add = 0f, mult = 1f;
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			if (On(Gear.VultureQuill)) add += 0.5f * (1f - n.life / (float)n.lifeMax);
			if (On(Gear.OpeningGambit) && n.life >= n.lifeMax) mult *= 2f;
			if (On(Gear.TinderCase) && Burning(n)) add += 0.15f;
			if (n.boss) {
				if (On(Gear.GiantslayerSleeve)) {
					add += 0.25f;
					m.ArmorPenetration += 15;
				}
				if (On(Gear.Titanbane)) add += titanStacks * 0.01f;
				if (On(Gear.DavidsSling) && rarity == 0) mult *= 2f;
			}
			if (On(Gear.PestilenceCodex) && Debuffs(n).Count >= 3) add += 0.15f;
			if (On(Gear.LuckyAce) && Main.rand.NextFloat() < 0.2f) m.SetCrit();
			if (On(Gear.HighRoller) && Main.rand.NextBool(6)) m.CritDamage += 1f;
			if (On(Gear.DuelistsPin) && riposteTimer == 0) {
				riposteTimer = 1200;
				m.SetCrit();
				add += 0.5f;
				CombatText.NewText(n.Hitbox, Color.White, "Riposte!");
				if (On(Gear.GiantKillersRapier) && n.boss) {
					m.FlatBonusDamage += Math.Min(n.life * 0.02f, SpellCardLoader.Scaled(300f));
				}
			}
			if (ghostCrit) {
				ghostCrit = false;
				m.SetCrit();
			}
			m.FinalDamage *= (1f + add) * mult;
		}

		static bool Burning(NPC n) => n.HasBuff(BuffID.OnFire) || n.HasBuff(BuffID.OnFire3) || n.HasBuff(BuffID.Burning);

		/// <summary>After a spell card hit. proc: the hit came from gear, so it doesn't make more attacks.</summary>
		public void OnCardHit(NPC n, int damage, bool crit, bool killed, bool proc, bool paper) {
			if (!Me) {
				return;
			}
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			lastCombatHit = (int)clock;
			if (On(Gear.TinderCase)) n.AddBuff(BuffID.OnFire, 240);
			if (On(Gear.RimedDeckbox)) {
				n.AddBuff(BuffID.Frostburn, 180);
				s.chill = Math.Max(s.chill, 180);
				if (++s.freezeHits >= 5) {
					s.freezeHits = 0;
					if (!n.boss) {
						n.GetGlobalNPC<CardNPC>().root = Math.Max(n.GetGlobalNPC<CardNPC>().root, 60);
						s.frozen = 60;
					}
				}
			}
			if (On(Gear.HuntersBookmark)) {
				s.mark = 300;
				s.markOwner = Player.whoAmI;
			}
			if (n.boss) {
				if (On(Gear.WyrmbaneQuill)) s.wyrm = 600;
				if (On(Gear.Titanbane)) {
					titanStacks = Math.Min(30, titanStacks + 1);
					titanTime = 600;
				}
				if (On(Gear.TitansRequiem) && ++requiemHits % 10 == 0) {
					Vector2 at = n.Center;
					Proc(() => Ctx(100f).Rain(W5Style.Fire, 1, 0.2f, 4f, 1f, at));
				}
			}
			if (crit) {
				if (On(Gear.LuckyAce)) CdReduce(30);
				if (On(Gear.DeadeyeAce)) s.exposed = 240;
			}
			if (paper && On(Gear.TrappersDeck) && !killed) {
				s.stuck = Math.Min(5, s.stuck + 1);
				if (s.stuck >= 5 && On(Gear.BattlemagesRegalia)) {
					Detonate(n, 1.5f);
					if (!n.boss) n.GetGlobalNPC<CardNPC>().root = Math.Max(n.GetGlobalNPC<CardNPC>().root, 60);
				}
			}
			if (On(Gear.BloodfrostVial) && Player.statLife < Player.statLifeMax2 / 2 && bloodfrostHealed < Player.statLifeMax2 / 20) {
				int heal = Math.Max(1, Player.statLifeMax2 / 100);
				bloodfrostHealed += heal;
				Player.Heal(heal);
			}
			if (On(Gear.ThermalBinder) && !killed && Burning(n) && s.chill > 0) {
				foreach (int b in new[] { BuffID.OnFire, BuffID.OnFire3, BuffID.Burning, BuffID.Frostburn }) {
					int i = n.FindBuffIndex(b);
					if (i >= 0) n.DelBuff(i);
				}
				s.chill = 0;
				Vector2 at = n.Center;
				GearBurst(at, 5f, damage, W5Style.Fire);
				if (On(Gear.FrostfireCodex)) {
					CardCtx k = Ctx(0f);
					k.Field(CardField.Kind.Pull, at, 6f, 3f, 0);
					Proc(() => k.Field(CardField.Kind.Damage, at, 4f, 3f, Math.Max(1, damage / 4)));
				}
			}
			if (!proc) {
				if (On(Gear.AfterimageRibbon) && Main.rand.NextBool(5)) {
					int again = Math.Max(1, damage / 2);
					int who = n.whoAmI;
					C.Delay(30, () => {
						NPC t = Main.npc[who];
						if (t.active && t.CanBeChasedBy()) DirectHit(Player, t, again, 0f, true);
					});
				}
				if (On(Gear.SplittingPrism)) {
					List<NPC> other = Near(n.Center, 15f, n.whoAmI);
					if (other.Count > 0) {
						int shard = Math.Max(1, damage * 3 / 10);
						Vector2 to = other[0].Center;
						Proc(() => {
							Projectile p = Projectile.NewProjectileDirect(Src, n.Center, (to - n.Center).SafeNormalize(Vector2.UnitX) * 14f, ModContent.ProjectileType<CardBolt>(), shard, 1f, Player.whoAmI, (int)W5Style.Light, 0, 0f);
							p.tileCollide = false;
						});
					}
				}
				if (On(Gear.ContagionQuill)) {
					List<int> debuffs = Debuffs(n);
					if (debuffs.Count > 0) {
						foreach (NPC o in Near(n.Center, 6f, n.whoAmI)) {
							foreach (int b in debuffs) {
								if (!o.HasBuff(b)) o.AddBuff(b, 180);
							}
						}
					}
				}
				if (On(Gear.PrismaticRibbon) && ++prismaticHits % 6 == 0) {
					Vector2 dir = (n.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int beam = Math.Max(1, damage * 6 / 10);
					Proc(() => W5.Beam(Src, n.Center - dir * 160f, n.Center + dir * 160f, beam, Player.whoAmI, W5Style.Light, DamageClass.Generic, 14));
				}
				if (On(Gear.SpectrumRibbon) && !killed) {
					if (s.colors == 7) {
						s.colors = 0;
						GearBurst(n.Center, 6f, damage * 2, W5Style.Petal);
						CombatText.NewText(n.Hitbox, Main.DiscoColor, "Rainbow!");
					}
					else {
						int missing = 7 & ~s.colors;
						int bit;
						do {
							bit = 1 << Main.rand.Next(3);
						} while ((missing & bit) == 0);
						s.colors |= bit;
					}
				}
			}
			if (killed) {
				OnCardKill(n, damage);
			}
		}

		void OnCardKill(NPC n, int damage) {
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			if (On(Gear.TallyLedger)) CdReduce(60);
			if (On(Gear.OverkillSigil) && n.life < 0) {
				int left = -n.life;
				List<NPC> next = Near(n.Center, 20f, n.whoAmI);
				if (next.Count > 0 && left > 0) DirectHit(Player, next[0], left, 0f, true);
			}
			if (On(Gear.CarrionCrown)) {
				Vector2 at = n.Center;
				Proc(() => Ctx(25f).Bolt(W5Style.Bone, 9f, 1, count: 2, spread: 1.2f, from: at, toward: at + new Vector2(0f, -100f)));
			}
			if (On(Gear.GrimLedger) && ++grimKills >= 15) {
				grimKills = 0;
				Proc(() => Ctx(40f).Orbit(W5Style.Void, 2, 8f, 6f));
			}
			if (On(Gear.VampiricContract) && contractTimer > 0 && contractRefund > 0) {
				Player.Heal(contractRefund);
				contractRefund = 0;
			}
			if (On(Gear.BountyBinder)) {
				Coins(n, (int)(n.value * 0.5f));
				if (Main.rand.NextBool(25)) Item.NewItem(n.GetSource_Loot(), n.Hitbox, SpellCardLoader.Random(Main.rand).ItemType);
			}
			if (On(Gear.CarrionSovereign)) {
				Vector2 at = n.Center;
				int boom = (int)Math.Min(n.lifeMax * 0.5f, SpellCardLoader.Scaled(150f));
				C.Delay(60, () => GearBurst(at, 8f, Math.Max(1, boom), W5Style.Bone));
			}
		}

		static void Coins(NPC n, int value) {
			int[] coin = { ItemID.PlatinumCoin, ItemID.GoldCoin, ItemID.SilverCoin, ItemID.CopperCoin };
			int[] worth = { 1000000, 10000, 100, 1 };
			for (int i = 0; i < 4; i++) {
				int count = value / worth[i];
				value %= worth[i];
				if (count > 0) Item.NewItem(n.GetSource_Loot(), n.Hitbox, coin[i], count);
			}
		}

		void Detonate(NPC n, float mult) {
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			int count = s.stuck;
			s.stuck = 0;
			for (int i = 0; i < 10; i++) Dust.NewDustPerfect(n.Center, DustID.Silver, Main.rand.NextVector2Circular(5f, 5f)).noGravity = true;
			DirectHit(Player, n, (int)(SpellCardLoader.Scaled(30f) * count * mult), 3f, true);
		}

		/// <summary>Any kill by this player (all damage), from <see cref="SpellGearNPC.OnKill"/>.</summary>
		public void OnAnyKill(NPC n) {
			if (On(Gear.WarLedger) && ++warKills >= 10) {
				warKills = 0;
				if (Cooling) {
					CdEnd();
					CombatText.NewText(Player.Hitbox, Color.OrangeRed, "War!");
				}
			}
			if (On(Gear.WarlordsLedger)) {
				lust = Math.Min(20, lust + 1);
				lustTime = 600;
			}
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			if (On(Gear.MarkedAce) && s.mark > 0) aceTimer = 0;
			if (On(Gear.PlagueQuill) && s.mark > 0) {
				List<int> debuffs = Debuffs(n);
				List<NPC> next = Near(n.Center, 25f, n.whoAmI);
				for (int i = 0; i < Math.Min(3, next.Count); i++) {
					SpellGearNPC o = next[i].GetGlobalNPC<SpellGearNPC>();
					o.mark = 300;
					o.markOwner = Player.whoAmI;
					foreach (int b in debuffs) next[i].AddBuff(b, 240);
				}
			}
			if (On(Gear.GlacialLens) && s.frozen > 0) {
				Vector2 at = n.Center;
				Proc(() => Ctx(20f).Ring(W5Style.Ice, 6, 9f, 0, 1f, at));
			}
			if (On(Gear.PyreLens) && Burning(n)) {
				foreach (NPC o in Near(n.Center, 8f, n.whoAmI)) o.AddBuff(BuffID.OnFire3, 240);
				GearBurst(n.Center, 8f, SpellCardLoader.Scaled(40f), W5Style.Fire);
			}
		}

		// ------------------------------------------------------------------ direct hits

		/// <summary>A spell card hit dealt straight to an enemy (no projectile), with every spell card hit effect.</summary>
		public static void DirectHit(Player p, NPC n, int damage, float knockback, bool proc) {
			SpellGearPlayer g = p.GetModPlayer<SpellGearPlayer>();
			NPC.HitModifiers m = n.GetIncomingStrikeModifiers(DamageClass.Default, 0);
			g.ModifyCardHit(n, ref m, -1);
			int dealt = Math.Max(1, (int)(m.FinalDamage.ApplyTo(damage) + m.FlatBonusDamage.Value));
			bool crit = false;
			// SetCrit can't be read back here, so direct hits roll the Lucky Ace themselves.
			if (g.On(Gear.LuckyAce) && Main.rand.NextFloat() < 0.2f) {
				crit = true;
			}
			if (proc) {
				procDepth++;
			}
			try {
				p.ApplyDamageToNPC(n, dealt, knockback, Math.Sign(n.Center.X - p.Center.X) == 0 ? 1 : Math.Sign(n.Center.X - p.Center.X), crit);
			}
			finally {
				if (proc) {
					procDepth--;
				}
			}
			g.OnCardHit(n, dealt, crit, !n.active || n.life <= 0, proc, false);
		}

		// ------------------------------------------------------------------ weapon and minion hits

		bool IsCard(Projectile p) => p.GetGlobalProjectile<SpellGearShot>().card;

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => ModifyWeapon(target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) {
			if (!IsCard(proj)) {
				ModifyWeapon(target, ref modifiers);
			}
		}

		void ModifyWeapon(NPC n, ref NPC.HitModifiers m) {
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			if (On(Gear.HuntersBookmark) && s.mark > 0) m.FinalDamage *= 1.12f;
			if (On(Gear.WyrmbaneQuill) && s.wyrm > 0) m.FinalDamage *= 1f + Math.Min(0.16f, Debuffs(n).Count * 0.02f);
			if (ghostCrit) {
				ghostCrit = false;
				m.SetCrit();
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnWeaponHit(target, hit, damageDone, false);

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (!IsCard(proj)) {
				OnWeaponHit(target, hit, damageDone, proj.minion || ProjectileID.Sets.MinionShot[proj.type] || proj.sentry);
			}
		}

		void OnWeaponHit(NPC n, NPC.HitInfo hit, int damage, bool minion) {
			if (!Me || procDepth > 0) {
				return;
			}
			lastCombatHit = (int)clock;
			bool cooling = Cooling;
			SpellGearNPC s = n.GetGlobalNPC<SpellGearNPC>();
			if (minion) {
				if (On(Gear.ConductorsWand) && Main.rand.NextBool(10)) CdReduce(30);
				return;
			}
			if (On(Gear.BattleMetronome) && metronomeBudget < 60) {
				metronomeBudget += 9;
				CdReduce(9);
			}
			if (On(Gear.SpellswordConduit)) swordStore = Math.Min(0.5f, swordStore + 0.01f);
			if (On(Gear.SpellstrikeGauntlet) && strikeHits > 0) {
				strikeHits--;
				DirectHit(Player, n, SpellCardLoader.Scaled(15f), 0f, true);
			}
			if (On(Gear.AceUpTheSleeve) && aceTimer == 0) {
				aceTimer = 1800;
				if (On(Gear.MarkedAce)) {
					s.mark = 300;
					s.markOwner = Player.whoAmI;
				}
				FreeCast(Pick(c => c.Types.HasFlag(CardType.Offensive)));
				if (On(Gear.AceOfAces)) {
					for (int i = 1; i <= 3; i++) {
						C.Delay(i * 60, () => FreeCast(Pick(c => c.Types.HasFlag(CardType.Offensive)), 0.5f));
					}
				}
			}
			if (On(Gear.BattlemageGauntlet) && Main.rand.NextBool(8)) {
				List<NPC> other = Near(n.Center, 25f, n.whoAmI);
				if (other.Count > 0) ThrowPaper(Player.Center, other[0].Center);
			}
			if (On(Gear.TrappersDeck) && s.stuck > 0) Detonate(n, 1f);
			if (On(Gear.CinderGauntlet) && Burning(n) && s.cinderCd == 0) {
				s.cinderCd = 60;
				GearBurst(n.Center, 4f, Math.Max(1, damage / 4), W5Style.Fire);
			}
			if (On(Gear.IronTempo) && cooling && ++ironHits % 5 == 0) {
				GearBurst(n.Center, 6f, SpellCardLoader.Scaled(30f), W5Style.Steel);
			}
			if (On(Gear.SpellbladeCodex) && !cooling) {
				int bolt = Math.Max(1, damage / 5);
				Vector2 to = n.Center;
				Proc(() => {
					Projectile p = Projectile.NewProjectileDirect(Src, Player.Center, (to - Player.Center).SafeNormalize(Vector2.UnitX) * 13f, ModContent.ProjectileType<CardBolt>(), bolt, 1f, Player.whoAmI, (int)W5Style.Void, 1, 0f);
					p.tileCollide = false;
				});
			}
		}

		// ------------------------------------------------------------------ getting hit

		public override bool FreeDodge(Player.HurtInfo info) {
			if (On(Gear.MirrorglassAegis) && aegisCd == 0) {
				aegisCd = 900;
				Player.SetImmuneTimeForAllTypes(60);
				CombatText.NewText(Player.Hitbox, Color.LightCyan, "Shattered", true);
				if (Me) Proc(() => Ctx(30f).Ring(W5Style.Ice, 12, 10f));
				return true;
			}
			if (On(Gear.SleightOfHand) && Main.rand.NextBool(10)) {
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 80 : 40);
				CdReduce(120);
				CombatText.NewText(Player.Hitbox, Color.MediumPurple, "Sleight", true);
				if (Me) {
					Vector2 old = Player.Center;
					if (On(Gear.IllusionistsCape)) {
						Vector2 from = info.DamageSource.SourceNPCIndex >= 0 ? Main.npc[info.DamageSource.SourceNPCIndex].Center : Player.Center - Vector2.UnitX * Player.direction;
						Vector2 to = Player.Center + (Player.Center - from).SafeNormalize(Vector2.UnitX) * 128f;
						if (!Collision.SolidCollision(to - Player.Size / 2f, Player.width, Player.height)) {
							Player.Teleport(to - Player.Size / 2f, TeleportationStyleID.RodOfDiscord);
						}
						foreach (NPC n in Near(old, 8f)) n.AddBuff(BuffID.Confused, 180);
					}
					if (On(Gear.Frostveil)) {
						foreach (NPC n in Near(old, 8f)) {
							if (!n.boss) {
								n.GetGlobalNPC<CardNPC>().root = Math.Max(n.GetGlobalNPC<CardNPC>().root, 90);
								n.GetGlobalNPC<SpellGearNPC>().frozen = 90;
								n.AddBuff(BuffID.Frostburn, 90);
							}
						}
					}
					if (On(Gear.PhantomTroupe)) Illusion(old);
				}
				return true;
			}
			return false;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (On(Gear.QuickguardHolster) && quickguard > 0) {
				quickguard = 0;
				modifiers.FinalDamage *= 0.5f;
			}
			if (barrier > 0) {
				modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => {
					int taken = Math.Min(barrier, info.Damage - 1);
					if (taken <= 0) {
						return;
					}
					barrier -= taken;
					info.Damage -= taken;
					if (barrier <= 0) {
						barrier = 0;
						if (On(Gear.GuardianDeck)) Player.Heal(Player.statLifeMax2 / 10);
					}
				};
			}
		}

		public override void OnHurt(Player.HurtInfo info) {
			if (!Me) {
				return;
			}
			if (On(Gear.GlassSleeve)) CdAdd(180);
			if (On(Gear.ShatterglassSleeve)) Proc(() => Ctx(30f).Ring(W5Style.Ice, 8, 9f));
			if (On(Gear.EmergencyBookmark) && emergencyCd == 0 && Player.statLife < Player.statLifeMax2 * 0.3f) {
				emergencyCd = 5400;
				CdEnd();
				CombatText.NewText(Player.Hitbox, Color.LightGreen, "Emergency!", true);
				if (On(Gear.EpiloguePage)) {
					Player.SetImmuneTimeForAllTypes(120);
					epilogueHeal = true;
				}
			}
			if (On(Gear.PanicButton) && Main.rand.NextBool(6)) {
				FreeCast(Pick(c => c.Types.HasFlag(CardType.Defensive)));
				if (On(Gear.PanicRoom)) {
					foreach (Projectile p in Main.ActiveProjectiles) {
						if (p.hostile && p.DistanceSQ(Player.Center) < 192f * 192f) p.Kill();
					}
				}
				if (On(Gear.EscapeButton)) CdEnd();
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (On(Gear.AceInTheHole) && aceTimer == 0) {
				aceTimer = 1800;
				Player.statLife = 1;
				Player.SetImmuneTimeForAllTypes(90);
				CombatText.NewText(Player.Hitbox, Color.Gold, "Ace in the Hole!", true);
				return false;
			}
			if (On(Gear.SaintsReliquary) && reliqCd == 0) {
				reliqCd = 7200;
				Player.statLife = Math.Max(1, (int)(Player.statLifeMax2 * 0.4f));
				Player.SetImmuneTimeForAllTypes(120);
				CdEnd();
				CombatText.NewText(Player.Hitbox, new Color(255, 245, 190), "Saved", true);
				return false;
			}
			return true;
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (On(Gear.PaperFortress) && barrier > 0 && Me) {
				DirectHit(Player, npc, SpellCardLoader.Scaled(30f), 9f, true);
			}
		}
	}
}
