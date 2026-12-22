using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Items.SpellCards.Gear;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Spell card accessories (<see cref="SpellGear"/>). Each tick the equipped ones switch on their flag and their
	/// parts' flags (<see cref="on"/>), so an effect never stacks with itself. This half holds the state, stats, casting
	/// hooks (called from <see cref="SpellCard.UseItem"/>) and per-tick effects; SpellGearPlayer2.cs holds hits and hurts.
	/// </summary>
	public partial class SpellGearPlayer : ModPlayer
	{
		readonly bool[] on = new bool[(int)Gear.Count];

		public bool On(Gear g) => on[(int)g];

		public void Enable(GearDef d) {
			on[(int)d.Id] = true;
			foreach (GearDef p in d.PartDefs) {
				Enable(p);
			}
		}

		public override void ResetEffects() => Array.Clear(on);

		/// <summary>Damage multiplier for the card being cast (read by <see cref="CardCtx"/>).</summary>
		public float castMult = 1f;
		/// <summary>Above 0 while gear (not a card) spawns attacks: those hits don't set off more on-hit attacks.</summary>
		public static int procDepth;

		// ------------------------------------------------------------------ state
		uint clock;
		bool wasCooling;
		int lastCastTick = -9999, prevCastTick = -9999;
		readonly int[] typeTick = { -99999, -99999, -99999 };
		public int stillTime, idle;
		float patience, swordStore, sanguinePaid, travelled;
		int holster, spareRefill, afterglow, epilogueTimer, quickguard, trifecta, traveler, encore, encoreTime, finaleArmed;
		bool spareCharge = true, sanguinePrimed, epilogueHeal, usedSpare, ghostCrit;
		int strikeHits, sigStacks, deckBonusCount, aceTimer, emergencyCd, aegisCd, reliqCd, monkCd, storm, ghost, dash;
		int metronomeBudget, ironHits, prismaticHits, grimKills, warKills, lust, lustTime, titanStacks, titanTime, requiemHits;
		int cufflink, riposteTimer, contractTimer, contractRefund, lastCombatHit = -9999, combatTicks, bloodfrostHealed;
		public int barrier, barrierTime;
		readonly HashSet<int> dashHit = new HashSet<int>();

		bool Cooling => Player.HasBuff(ModContent.BuffType<SpellCooldown>());
		bool Me => Player.whoAmI == Main.myPlayer;
		public bool InCombat => clock - lastCombatHit < 120;
		CardPlayer C => Player.GetModPlayer<CardPlayer>();

		int CooldownIndex => Player.FindBuffIndex(ModContent.BuffType<SpellCooldown>());

		public void CdReduce(int ticks) {
			int i = CooldownIndex;
			if (i >= 0) {
				Player.buffTime[i] = Math.Max(1, Player.buffTime[i] - ticks);
			}
		}

		public void CdAdd(int ticks) {
			int i = CooldownIndex;
			if (i >= 0) {
				Player.buffTime[i] += ticks;
			}
			else {
				Player.AddBuff(ModContent.BuffType<SpellCooldown>(), ticks);
			}
		}

		public void CdEnd() => Player.ClearBuff(ModContent.BuffType<SpellCooldown>());

		int CdLeft {
			get {
				int i = CooldownIndex;
				return i >= 0 ? Player.buffTime[i] : 0;
			}
		}

		/// <summary>A context for gear attacks: damage is baseDamage scaled by world progress.</summary>
		public CardCtx Ctx(float baseDamage) => new CardCtx(Player, new CardDef { Name = "Gear", BaseDamage = baseDamage }, true);

		/// <summary>Runs gear attacks so their hits count as spell card damage but don't set off more on-hit attacks.</summary>
		public static void Proc(Action a) {
			procDepth++;
			try {
				a();
			}
			finally {
				procDepth--;
			}
		}

		IEntitySource Src => Player.GetSource_ItemUse(Player.HeldItem, "SpellCard");

		public void GearBurst(Vector2 at, float tiles, int damage, W5Style style) =>
			Proc(() => W5.Burst(Src, at, tiles * 16f, damage, 3f, Player.whoAmI, style, DamageClass.Generic));

		public static List<NPC> Near(Vector2 at, float tiles, int except = -1) {
			List<NPC> list = new List<NPC>();
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.whoAmI != except && n.CanBeChasedBy() && n.Distance(at) < tiles * 16f) {
					list.Add(n);
				}
			}
			list.Sort((a, b) => a.DistanceSQ(at).CompareTo(b.DistanceSQ(at)));
			return list;
		}

		/// <summary>
		/// Cards an accessory may cast on its own. Never Utility cards (any card with the Utility type): a surprise
		/// Recall, Swap or dash in the middle of a fight does more harm than good. Never cards that cost life either
		/// (Overload, Blood Pact, Final Gambit; Exchange is already out as a Utility card).
		/// The Wild Card has its own pool (SpellCardList.CastRandom) and can pick any card, Utility and life-costing ones included.
		/// </summary>
		static List<CardDef> Pool(Predicate<CardDef> match) => SpellCardLoader.Cards.FindAll(c =>
			c.Name is not ("WildCard" or "CopyCard" or "Quickdraw" or "DoubleCast" or "Amplify" or "Overload" or "BloodPact" or "FinalGambit")
			&& !c.Types.HasFlag(CardType.Utility) && match(c));

		static CardDef Pick(Predicate<CardDef> match) {
			List<CardDef> pool = Pool(match);
			return pool.Count == 0 ? null : pool[Main.rand.Next(pool.Count)];
		}

		/// <summary>Casts a card's effect without its cooldown or cost (gear auto-casts).</summary>
		public void FreeCast(CardDef def, float mult = 1f) {
			if (def == null) {
				return;
			}
			castMult = DamageMult(def, false) * mult;
			CombatText.NewText(Player.Hitbox, new Color(255, 220, 120), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Items." + def.Name + ".DisplayName"));
			SpellCard.Cast(Player, def, false);
			castMult = 1f;
		}

		int ActiveFx() {
			int n = 0;
			foreach (int t in C.timer) {
				if (t > 0) {
					n++;
				}
			}
			return n;
		}

		// ------------------------------------------------------------------ casting

		/// <summary>Whether a card can be used during the cooldown (spare charge, Blood Contract, Afterglow).</summary>
		public bool CanBypass() {
			if (On(Gear.AfterglowHourglass) && afterglow > 0) return true;
			if (On(Gear.SpareSleeve) && spareCharge) return true;
			return On(Gear.BloodContract) && Player.statLife > ContractCost() + 1;
		}

		int ContractCost() => (int)(Player.statLifeMax2 * 0.02f * CdLeft / 60f);

		float DamageMult(CardDef def, bool spend) {
			float add = 0f, mult = 1f;
			CardDef last = C.lastCard >= 0 && C.lastCard < SpellCardLoader.Cards.Count ? SpellCardLoader.Cards[C.lastCard] : null;
			if (On(Gear.ArcaneConduit)) {
				float best = 0f;
				foreach (DamageClass dc in new[] { DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Summon }) {
					best = Math.Max(best, Player.GetTotalDamage(dc).Additive - 1f);
				}
				add += best * 0.5f;
			}
			if (On(Gear.GlassSleeve)) add += 0.3f;
			if (On(Gear.GunslingersHolster) && holster > 0) add += 0.4f;
			if (On(Gear.PatienceBead)) add += patience;
			if (On(Gear.MixedDeck) && last != null && (last.Types & def.Types) == 0) add += 0.2f;
			if (On(Gear.SignaturePin) && last == def) add += 0.15f * Math.Min(3, sigStacks + 1);
			if (On(Gear.HumbleSleeve) && def.Rarity == 0) add += 0.3f;
			if (On(Gear.DeckBox)) add += Math.Min(0.4f, deckBonusCount * 0.02f);
			if (On(Gear.SpellswordConduit)) add += swordStore;
			if (On(Gear.ScholarsInkwell)) add += Math.Min(0.2f, Player.statMana / 20 * 0.01f);
			if (On(Gear.StillwaterCharm)) add += Math.Min(0.25f, stillTime / 60 * 0.05f);
			if (On(Gear.OracleLens)) add += 0.04f * ActiveFx();
			if (On(Gear.TravelersDeck) && traveler > 0 && def.Types.HasFlag(CardType.Offensive)) add += 0.5f;
			if (On(Gear.EncoreHourglass) && encore > 0) add += 0.25f;
			if (On(Gear.WarlordsLedger)) add += lust * 0.01f;
			if (On(Gear.SanguineQuill) && sanguinePrimed) mult *= 3f;
			if (On(Gear.StagehandsBead) && idle >= 1200) mult *= 2f;
			if (spend) {
				holster = 0;
				patience = 0f;
				swordStore = 0f;
				sigStacks = last == def ? Math.Min(3, sigStacks + 1) : 0;
			}
			return (1f + add) * mult;
		}

		float CooldownMult(CardDef def, int casts) {
			float m = 1f;
			CardDef last = C.lastCard >= 0 && C.lastCard < SpellCardLoader.Cards.Count ? SpellCardLoader.Cards[C.lastCard] : null;
			if (On(Gear.ShufflersGlove)) m *= 0.88f;
			if (On(Gear.SandTimerSleeve) && def.Cooldown >= 30f) m *= 0.75f;
			if (On(Gear.BloodInk)) m *= 0.65f;
			if (On(Gear.MixedDeck) && last != null && (last.Types & def.Types) == 0) m *= 0.85f;
			if (On(Gear.HumbleSleeve) && def.Rarity == 0) m *= 0.8f;
			if (On(Gear.ErrandBook) && def.Types.HasFlag(CardType.Utility)) m *= 0.5f;
			if (On(Gear.CloverLedger) && casts > 1) m *= 0.7f;
			if (On(Gear.EncoreHourglass) && encore > 0) m *= 0.5f;
			return m;
		}

		void PayLife(int amount) {
			amount = Math.Min(amount, Player.statLife - 1);
			if (amount <= 0) {
				return;
			}
			Player.statLife -= amount;
			CombatText.NewText(Player.Hitbox, CombatText.DamagedFriendly, amount);
			if (On(Gear.SanguineQuill) && !sanguinePrimed) {
				sanguinePaid += amount;
				if (sanguinePaid >= Player.statLifeMax2) {
					sanguinePrimed = true;
					sanguinePaid = 0f;
					CombatText.NewText(Player.Hitbox, Color.Crimson, "Sanguine", true);
				}
			}
			if (On(Gear.CrimsonCovenant) && Me) {
				List<NPC> near = Near(Player.Center, 40f);
				if (near.Count > 0) {
					DirectHit(Player, near[0], amount * 3, 0f, true);
				}
			}
		}

		/// <summary>
		/// Called by <see cref="SpellCard.UseItem"/>: casts the card with every gear effect, and returns the cooldown to set
		/// in ticks (or -1 to keep the current one, for a card used during the cooldown).
		/// </summary>
		public int UseCard(CardDef def, bool meta, bool doubleCast, bool quickdraw) {
			bool bypass = Cooling;
			usedSpare = false;
			if (bypass) {
				if (On(Gear.AfterglowHourglass) && afterglow > 0) {
					afterglow = 0;
				}
				else if (On(Gear.SpareSleeve) && spareCharge) {
					spareCharge = false;
					usedSpare = true;
				}
				else if (On(Gear.BloodContract)) {
					int cost = ContractCost();
					PayLife(cost);
					contractRefund = cost;
					contractTimer = 300;
				}
			}
			if (On(Gear.BloodInk)) {
				PayLife((int)(Player.statLifeMax2 * 0.08f));
			}
			bool finale = On(Gear.StagehandsBead) && idle >= 1200;
			EmpowermentPlayer emp = Player.GetModPlayer<EmpowermentPlayer>();
			castMult = DamageMult(def, true) * (meta ? 1f : emp.CardDamage(def));
			sanguinePrimed = false;

			int casts = doubleCast ? 2 : 1;
			if (!meta) {
				if (On(Gear.FourLeafBookmark) && Main.rand.NextBool(10)) casts++;
				if (On(Gear.MirrorDeck) && usedSpare) casts++;
				if (On(Gear.PilgrimsCodex) && travelled >= 1600f) {
					casts++;
					travelled = 0f;
				}
			}
			for (int i = 0; i < casts; i++) {
				SpellCard.Cast(Player, def, true);
			}
			castMult = 1f;

			float seconds = def.Cooldown * (quickdraw ? 0.5f : 1f) * (meta ? 1f : CooldownMult(def, casts));
			if (!meta) {
				seconds = emp.CardCooldown(def, seconds);
				emp.CardCast(def);
			}
			if (!meta && On(Gear.GamblersDie)) {
				if (Main.rand.NextBool(4)) {
					seconds = 0f;
					CombatText.NewText(Player.Hitbox, Color.Gold, "Lucky!");
					if (On(Gear.CroupiersGlove)) {
						GearBurst(Player.Center, 10f, SpellCardLoader.Scaled(60f), W5Style.Brass);
					}
				}
				else {
					seconds *= 1.15f;
				}
			}
			if (!meta && On(Gear.GrandCroupier) && Main.rand.NextBool(3)) {
				switch (Main.rand.Next(3)) {
					case 0:
						seconds = 0f;
						CombatText.NewText(Player.Hitbox, Color.Gold, "Free Spin!");
						break;
					case 1:
						Player.Heal((int)(Player.statLifeMax2 * 0.15f));
						break;
					default:
						Proc(() => Ctx(40f).Ring(W5Style.Brass, 8, 9f, 1));
						break;
				}
			}
			if (!meta) {
				AfterCast(def, casts, finale);
			}
			idle = 0;
			prevCastTick = lastCastTick;
			lastCastTick = (int)clock;
			if (bypass) {
				return -1;
			}
			return (int)(seconds * 60f);
		}

		void AfterCast(CardDef def, int casts, bool finale) {
			if (!Me) {
				return;
			}
			Vector2 dir = (Main.MouseWorld - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);
			if (On(Gear.CardThrowersBracer)) {
				List<NPC> near = Near(Player.Center, 35f);
				for (int i = 0; i < 3; i++) {
					Vector2 to = near.Count > 0 ? near[i % near.Count].Center : Player.Center + dir.RotatedBy((i - 1) * 0.25f) * 200f;
					ThrowPaper(Player.Center, to);
				}
			}
			if (On(Gear.OrigamiShield)) {
				barrier = Math.Max(barrier, (int)(Player.statLifeMax2 * 0.08f));
				barrierTime = 360;
			}
			if (On(Gear.ReliquarySleeve)) {
				CardHeal((int)(Player.statLifeMax2 * 0.02f * def.Cooldown / 10f));
			}
			if (On(Gear.StageCurtain)) {
				Player.SetImmuneTimeForAllTypes(Math.Max(Player.immuneTime, 45));
			}
			if (On(Gear.HolyWaterVial) && def.Types.HasFlag(CardType.Defensive)) {
				for (int i = 0; i < Player.MaxBuffs; i++) {
					int t = Player.buffType[i];
					if (t > 0 && Main.debuff[t] && t != ModContent.BuffType<SpellCooldown>() && !BuffID.Sets.NurseCannotRemoveDebuff[t]) {
						Player.DelBuff(i);
						i--;
					}
				}
			}
			if (On(Gear.SanctumBell) && def.Types.HasFlag(CardType.Defensive)) {
				foreach (NPC n in Near(Player.Center, 15f)) {
					if (!n.boss) {
						n.GetGlobalNPC<Systems.CardNPC>().root = Math.Max(n.GetGlobalNPC<Systems.CardNPC>().root, 60);
					}
				}
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f }, Player.Center);
			}
			if (On(Gear.FlourishAnklet)) {
				Player.velocity = dir * 12f;
				dash = 15;
				dashHit.Clear();
				if (On(Gear.GhoststepAnklet)) {
					ghost = 180;
					ghostCrit = true;
				}
				if (On(Gear.PhantomTroupe)) {
					Illusion(Player.Center);
				}
			}
			if (On(Gear.InkwellCharm)) {
				int mana = Player.statManaMax2 / 4;
				Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + mana);
				Player.ManaEffect(mana);
			}
			if (On(Gear.ConductorsCufflink)) cufflink = 360;
			if (On(Gear.SpellstrikeGauntlet)) strikeHits = 3;
			if (On(Gear.TwinHolster) && clock - lastCastTick <= 120) {
				GearBurst(Player.Center, 12f, SpellCardLoader.Scaled(80f), W5Style.Fire);
			}
			if (On(Gear.SixshooterRig) && clock - prevCastTick <= 240) {
				prevCastTick = -9999;
				Proc(() => Ctx(60f).Bolt(W5Style.Fire, 11f, 1, 0f, 1, 6, MathHelper.Pi * 0.6f));
			}
			if (On(Gear.KaleidoscopeDeck)) {
				for (int i = 0; i < 3; i++) {
					if (def.Types.HasFlag((CardType)(1 << i))) {
						typeTick[i] = (int)clock;
					}
				}
				bool all = true;
				foreach (int t in typeTick) {
					all &= clock - t <= 1800;
				}
				if (all) {
					trifecta = 600;
					typeTick[0] = typeTick[1] = typeTick[2] = -99999;
					CombatText.NewText(Player.Hitbox, new Color(255, 220, 120), "Trifecta!", true);
				}
				else if (On(Gear.KaleidoscopeCrown) && trifecta > 0) {
					FreeCast(Pick(c => (c.Types & def.Types) == 0));
				}
			}
			if (On(Gear.CommonersCrest) && def.Rarity == 0 && Main.rand.NextBool(4)) {
				FreeCast(Pick(c => c.Rarity == 0 && c != def));
			}
			if (On(Gear.HemoglassVial) && Player.statLife < Player.statLifeMax2 / 2) {
				int hit = Near(Player.Center, 8f).Count;
				GearBurst(Player.Center, 8f, SpellCardLoader.Scaled(40f), W5Style.Fire);
				if (hit > 0) {
					Player.Heal((int)(Player.statLifeMax2 * 0.02f * hit));
				}
			}
			if (On(Gear.MaestrosCufflink) || On(Gear.MaestrosBaton)) {
				int cardDamage = SpellCardLoader.Scaled(def.BaseDamage > 0f ? def.BaseDamage : 20f);
				foreach (Projectile m in Main.ActiveProjectiles) {
					if (m.owner != Player.whoAmI || !m.minion) {
						continue;
					}
					if (On(Gear.MaestrosCufflink)) {
						List<NPC> t = Near(m.Center, 40f);
						if (t.Count > 0) {
							Proc(() => Ctx(20f).Bolt(W5Style.Music, 10f, 1, from: m.Center, toward: t[0].Center));
						}
					}
					if (On(Gear.MaestrosBaton)) {
						GearBurst(m.Center, 6f, cardDamage / 4, W5Style.Music);
					}
				}
			}
			if (On(Gear.PhantomDeck)) {
				C.Delay(180, () => FreeCast(def, 0.5f));
			}
			if (finale) {
				GearBurst(Player.Center, 15f, SpellCardLoader.Scaled(80f), W5Style.Star);
				for (int i = 0; i < 30; i++) {
					Dust.NewDustPerfect(Player.Center, DustID.FireworkFountain_Yellow + Main.rand.Next(4), Main.rand.NextVector2Circular(12f, 12f)).noGravity = true;
				}
				if (On(Gear.EncoreHourglass)) {
					finaleArmed = 1;
				}
			}
			else if (encore > 0) {
				encore--;
			}
			if (finaleArmed == 1) {
				finaleArmed = 0;
				encore = 2;
				encoreTime = 600;
			}
			if (On(Gear.TravelersDeck)) {
				if (def.Types.HasFlag(CardType.Offensive)) traveler = 0;
				if (def.Types.HasFlag(CardType.Utility)) traveler = 600;
			}
			if (On(Gear.AfterglowHourglass) && def.Cooldown >= 30f) afterglow = 600;
			if (On(Gear.CloverLedger) && casts > 1) {
				for (int i = 0; i < 2; i++) {
					Item.NewItem(Player.GetSource_Accessory(Player.HeldItem), Player.Hitbox, ItemID.Heart);
				}
			}
			if (epilogueHeal) {
				epilogueHeal = false;
				Player.Heal((int)(Player.statLifeMax2 * 0.2f));
			}
		}

		public void ThrowPaper(Vector2 from, Vector2 to) {
			Proc(() => {
				foreach (Projectile p in Ctx(20f).Bolt(W5Style.Steel, 13f, 0, from: from, toward: to)) {
					p.GetGlobalProjectile<Systems.SpellGearShot>().paper = true;
				}
			});
		}

		void Illusion(Vector2 at) {
			for (int i = 0; i < 12; i++) {
				Dust.NewDustPerfect(at, DustID.Shadowflame, Main.rand.NextVector2Circular(3f, 3f)).noGravity = true;
			}
			C.Delay(90, () => GearBurst(at, 8f, SpellCardLoader.Scaled(60f), W5Style.Void));
		}

		/// <summary>Healing from a spell card (Mender's Bookmark, Saint's Bookmark).</summary>
		public void CardHeal(int amount) {
			if (On(Gear.MendersBookmark)) {
				amount = (int)(amount * 1.3f);
			}
			int over = amount - (Player.statLifeMax2 - Player.statLife);
			Player.Heal(Math.Max(1, amount));
			if (over > 0 && On(Gear.MendersBookmark)) {
				barrier = Math.Min((int)(Player.statLifeMax2 * 0.15f), barrier + over);
				barrierTime = Math.Max(barrierTime, 480);
			}
			if (over > 0 && On(Gear.SaintsBookmark) && Me) {
				GearBurst(Player.Center, 10f, over * 3, W5Style.Light);
			}
		}

		public float FxDuration => On(Gear.LastingInk) ? 1.4f : 1f;
		public float Area => On(Gear.ExpandingLens) ? 1.35f : 1f;

		// ------------------------------------------------------------------ stats and ticks

		public override void PostUpdateEquips() {
			if (On(Gear.TempoMantle)) {
				if (Cooling) Player.statDefense += 8;
				else Player.moveSpeed += 0.1f;
			}
			if (On(Gear.ZenHourglass) && stillTime >= 120) Player.statDefense += 10;
			if (On(Gear.ConductorsCufflink) && cufflink > 0) Player.GetDamage(DamageClass.Summon) += 0.25f;
			if (On(Gear.IndelibleInk) && ActiveFx() >= 3) {
				Player.GetDamage(DamageClass.Generic) += 0.15f;
				Player.statDefense += 8;
			}
			if (On(Gear.KaleidoscopeDeck) && trifecta > 0) {
				Player.GetDamage(DamageClass.Generic) += 0.15f;
				Player.statDefense += 10;
				Player.moveSpeed += 0.2f;
			}
			if (On(Gear.WarlordsLedger) && lust > 0) Player.GetDamage(DamageClass.Generic) += lust * 0.01f;
			if (On(Gear.GhoststepAnklet) && ghost > 0) Player.aggro -= 1500;
			if (On(Gear.PaperCitadel) && barrier > 0) {
				Player.noKnockback = true;
				for (int i = 0; i < Player.buffImmune.Length; i++) {
					if (Main.debuff[i] && i != ModContent.BuffType<SpellCooldown>()) {
						Player.buffImmune[i] = true;
					}
				}
			}
		}

		public override void PostUpdate() {
			clock++;
			if (Player.dead) {
				wasCooling = false;
				return;
			}
			bool cooling = Cooling;
			if (wasCooling && !cooling) {
				OnReady();
			}
			wasCooling = cooling;

			stillTime = Player.velocity.LengthSquared() < 0.01f && Player.itemAnimation == 0 ? stillTime + 1 : 0;
			idle++;
			travelled += Player.velocity.Length();
			if (!On(Gear.PilgrimsCodex)) travelled = 0f;
			Tick(ref holster); Tick(ref afterglow); Tick(ref epilogueTimer); Tick(ref quickguard); Tick(ref trifecta); Tick(ref traveler);
			Tick(ref emergencyCd); Tick(ref aegisCd); Tick(ref reliqCd); Tick(ref monkCd); Tick(ref ghost); Tick(ref cufflink);
			Tick(ref riposteTimer); Tick(ref contractTimer);
			if (encoreTime > 0 && --encoreTime == 0) encore = 0;
			if (lustTime > 0 && --lustTime == 0) lust = 0;
			if (titanTime > 0 && --titanTime == 0) titanStacks = 0;
			if (barrierTime > 0 && --barrierTime == 0) barrier = 0;
			if (clock % 60 == 0) {
				metronomeBudget = 0;
				bloodfrostHealed = 0;
			}
			if (ghost == 0) ghostCrit = false;
			if (On(Gear.AceUpTheSleeve)) Tick(ref aceTimer);

			if (On(Gear.PatienceBead) && !cooling && clock % 60 == 0) patience = Math.Min(0.6f, patience + 0.02f);
			if (On(Gear.StillHandCharm) && cooling && stillTime > 0 && clock % 2 == 0) CdReduce(1);
			if (On(Gear.SpareSleeve) && !spareCharge && !cooling && ++spareRefill >= 900) {
				spareCharge = true;
				spareRefill = 0;
				CombatText.NewText(Player.Hitbox, Color.LightPink, "Spare charge");
			}
			if (cooling) spareRefill = 0;
			if (On(Gear.DeckBox) && clock % 30 == 0) {
				HashSet<int> kinds = new HashSet<int>();
				foreach (Item it in Player.inventory) {
					if (!it.IsAir && it.ModItem is SpellCard) kinds.Add(it.type);
				}
				deckBonusCount = kinds.Count;
			}
			if (InCombat) {
				if (On(Gear.ClockworkHeart) && ++combatTicks >= 1800) {
					combatTicks = 0;
					if (cooling) {
						CdEnd();
						CombatText.NewText(Player.Hitbox, new Color(230, 180, 80), "Wound up!");
					}
				}
				if (On(Gear.CodexOfSeasons) && clock % 2 == 0) {
					for (int i = 0; i < C.timer.Length; i++) {
						if (C.timer[i] > 1) C.timer[i]++;
					}
				}
			}
			if (dash > 0) {
				dash--;
				if (On(Gear.PilgrimsAnklet)) {
					Player.SetImmuneTimeForAllTypes(Math.Max(Player.immuneTime, 2));
					foreach (NPC n in Main.ActiveNPCs) {
						if (n.CanBeChasedBy() && n.Hitbox.Intersects(Player.Hitbox) && dashHit.Add(n.whoAmI) && Me) {
							DirectHit(Player, n, SpellCardLoader.Scaled(40f), 4f, true);
						}
					}
				}
			}
			if (!Me) {
				return;
			}
			if (On(Gear.ZenHourglass) && stillTime >= 120) Chill(Player.Center, 8f);
			if (On(Gear.BloodfrostVial) && Player.statLife < Player.statLifeMax2 / 2) Chill(Player.Center, 10f);
			if (On(Gear.MeditationBeads) && !cooling) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.hostile && p.DistanceSQ(Player.Center) < 96f * 96f) {
						Systems.SpellGearShot s = p.GetGlobalProjectile<Systems.SpellGearShot>();
						if (!s.slowed) {
							s.slowed = true;
							p.velocity *= 0.6f;
						}
					}
				}
			}
			if (On(Gear.MonksHourglass) && stillTime > 0 && monkCd == 0) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.hostile && p.damage > 0 && p.DistanceSQ(Player.Center) < 96f * 96f) {
						for (int i = 0; i < 8; i++) Dust.NewDustPerfect(p.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(3f, 3f)).noGravity = true;
						p.Kill();
						monkCd = 30;
						break;
					}
				}
			}
			if (On(Gear.StillwaterCharm) && stillTime > 0 && clock % 60 == 0) {
				int mana = Player.statManaMax2 * 4 / 100;
				Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + mana);
			}
			if (On(Gear.HermitsLoom) && stillTime >= 120 && clock % 60 == 0) {
				Player.Heal(Math.Max(1, Player.statLifeMax2 / 100));
				if (Near(Player.Center, 10f).Count > 0) {
					GearBurst(Player.Center, 10f, SpellCardLoader.Scaled(20f), W5Style.Leaf);
				}
			}
			if (On(Gear.WanderingLoom)) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == Player.whoAmI && p.type == ModContent.ProjectileType<CardField>() && (int)p.ai[0] != (int)CardField.Kind.Aura) {
						Vector2 to = Player.Center - p.Center;
						if (to.Length() > 8f) p.position += to.SafeNormalize(Vector2.Zero) * 1.5f;
					}
				}
			}
			if (storm > 0) {
				storm--;
				if (storm % 60 == 0) {
					List<NPC> t = Near(Player.Center, 25f);
					if (t.Count > 0) {
						NPC n = t[Main.rand.Next(Math.Min(3, t.Count))];
						Proc(() => W5.Beam(Src, Player.Center + new Vector2(0f, -80f), n.Center, SpellCardLoader.Scaled(50f), Player.whoAmI, W5Style.Electric, DamageClass.Generic, 14));
					}
				}
				if (storm % 4 == 0) Dust.NewDustPerfect(Player.Center + new Vector2(Main.rand.NextFloat(-30f, 30f), -80f), DustID.Electric, Vector2.Zero).noGravity = true;
			}
			if (On(Gear.PestilenceCodex) && clock % 60 == 0) {
				foreach (NPC n in Near(Player.Center, 50f)) {
					List<int> debuffs = Debuffs(n);
					if (debuffs.Count >= 3) {
						List<NPC> other = Near(n.Center, 15f, n.whoAmI);
						if (other.Count > 0) {
							int i = n.FindBuffIndex(debuffs[Main.rand.Next(debuffs.Count)]);
							if (i >= 0) other[0].AddBuff(n.buffType[i], Math.Max(60, n.buffTime[i]));
						}
					}
				}
			}
		}

		static void Tick(ref int t) {
			if (t > 0) t--;
		}

		public static List<int> Debuffs(NPC n) {
			List<int> list = new List<int>();
			for (int i = 0; i < NPC.maxBuffs; i++) {
				if (n.buffType[i] > 0 && n.buffTime[i] > 0 && Main.debuff[n.buffType[i]]) list.Add(n.buffType[i]);
			}
			return list;
		}

		static void Chill(Vector2 at, float tiles) {
			foreach (NPC n in Near(at, tiles)) {
				Systems.SpellGearNPC s = n.GetGlobalNPC<Systems.SpellGearNPC>();
				s.chill = Math.Max(s.chill, 20);
			}
		}

		void OnReady() {
			if (On(Gear.GunslingersHolster)) holster = 180;
			if (On(Gear.QuickguardHolster)) quickguard = 600;
			if (!Me) {
				return;
			}
			if (On(Gear.RechargeCoil)) GearBurst(Player.Center, 8f, SpellCardLoader.Scaled(40f), W5Style.Electric);
			if (On(Gear.FamiliarCard)) {
				for (int i = 0; i < 3; i++) {
					C.Delay(i * 15, () => {
						List<NPC> t = Near(Player.Center, 30f);
						if (t.Count > 0) {
							Proc(() => Ctx(15f).Bolt(W5Style.Star, 12f, 1, from: Player.Center + new Vector2(Player.direction * -20f, -30f), toward: t[Main.rand.Next(Math.Min(3, t.Count))].Center));
						}
					});
				}
			}
			if (On(Gear.StormCoil)) {
				List<NPC> t = Near(Player.Center, 20f);
				if (t.Count > 0) {
					Proc(() => Ctx(50f).Chain(W5Style.Electric, 5, 20f, 1f));
				}
			}
			if (On(Gear.StarfallCoil)) {
				List<NPC> t = Near(Main.MouseWorld, 30f);
				for (int i = 0; i < 5; i++) {
					Vector2 at = t.Count > 0 ? t[i % t.Count].Center : Main.MouseWorld + new Vector2(Main.rand.NextFloat(-80f, 80f), 0f);
					Proc(() => Ctx(30f).Rain(W5Style.Star, 1, 0.5f, 1.5f, 1f, at));
				}
			}
			if (On(Gear.TempestFamiliar)) storm = 480;
			if (On(Gear.CathedralBell)) {
				Player.Heal(Math.Max(1, Player.statLifeMax2 / 20));
				foreach (NPC n in Near(Player.Center, 15f)) n.AddBuff(BuffID.BrokenArmor, 300);
				GearBurst(Player.Center, 15f, SpellCardLoader.Scaled(40f), W5Style.Light);
				Terraria.Audio.SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.7f }, Player.Center);
			}
		}

		public override void OnRespawn() {
			barrier = barrierTime = 0;
			storm = 0;
			patience = 0f;
			wasCooling = false;
		}
	}
}
