using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.NPCs.Wave6;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;
using G = NotOriginal.Content.Items.Weapons.Magic;
using S = NotOriginal.Content.Items.Weapons.Summon;
using static NotOriginal.Common.Systems.ResonancePerk;

namespace NotOriginal.Common.Systems
{
	/// <summary>Wave 6 registrations: boss arenas, Boss Checklist entries and the Resonance table.</summary>
	public class Wave6Registry : ModSystem
	{
		private static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();

		public override void PostSetupContent() {
			RegisterArenas();
			RegisterResonance();
			RegisterBossChecklist();
		}

		public override void Unload() {
			BossArena.Arenas.Clear();
			Resonance.Table.Clear();
		}

		// ------------------------------------------------------------------ arenas
		private static void RegisterArenas() {
			void A<TNPC>(Func<Player, bool> f) where TNPC : ModNPC => BossArena.Arenas[ModContent.NPCType<TNPC>()] = f;
			static bool Underground(Player p) => p.ZoneDirtLayerHeight || p.ZoneRockLayerHeight || p.ZoneUnderworldHeight;

			// Earlier bosses.
			A<Content.NPCs.Rootwarden.Rootwarden>(p => p.ZoneOverworldHeight);
			A<Content.NPCs.Gloomcap.GloomcapSovereign>(p => p.ZoneGlowshroom);
			A<Content.NPCs.Matriarch.MirageMatriarch>(p => p.ZoneDesert || p.ZoneUndergroundDesert);
			A<Content.NPCs.Cinderbell.Cinderbell>(p => p.ZoneUnderworldHeight);
			A<Content.NPCs.Cantor.CantorOfTheDeep>(p => p.ZoneBeach);
			A<Content.NPCs.Refractor.Refractor>(p => p.ZoneHallow);
			A<Content.NPCs.Rimeheart.Rimeheart>(p => p.ZoneSnow);
			A<Content.NPCs.Archivist.Archivist>(p => p.ZoneDungeon);
			A<Content.NPCs.Herald.StarfallHerald>(p => p.ZoneSkyHeight || p.ZoneOverworldHeight);
			// Wave 6 bosses.
			A<Burrowmother>(Underground);
			A<Lanternkeeper>(p => p.ZoneOverworldHeight);
			A<VerdantColossus>(p => p.ZoneJungle);
			A<SerMirrin>(Underground);
			A<Heartbloom>(p => p.ZoneJungle);
			A<DuneSovereign>(p => p.ZoneDesert || p.ZoneUndergroundDesert);
		}

		// ------------------------------------------------------------------ resonance
		private static void RegisterResonance() {
			void Set(int trophy, int melee, int ranged, int magic, int summon) {
				if (melee > 0) Resonance.Add(melee, trophy, Echo);
				if (ranged > 0) Resonance.Add(ranged, trophy, Volley);
				if (magic > 0) Resonance.Add(magic, trophy, Shards);
				if (summon > 0) Resonance.Add(summon, trophy, Slots);
			}

			// Every boss weapon resonates with its boss's trophy.
			Set(T<RootwardenTrophyItem>(), T<M.Thornlash>(), T<R.Barkbow>(), 0, T<S.SproutlingStaff>());
			Set(T<GloomcapTrophyItem>(), T<M.Mycelium>(), T<R.Shroomshot>(), T<G.SporeWand>(), T<S.GlowcapStaff>());
			Set(T<MatriarchTrophyItem>(), T<M.MirageKhopesh>(), T<R.MirageLongbow>(), T<G.DuneTome>(), T<S.ScarabStaff>());
			Set(T<CinderbellTrophyItem>(), T<M.EmberRapier>(), T<R.BellmouthBlunderbuss>(), T<G.MoltenChime>(), T<S.CinderChimeRod>());
			Set(T<CantorTrophyItem>(), T<M.Tidebreaker>(), T<R.SirensCall>(), T<G.TidalHymn>(), T<S.CoralSpireStaff>());
			Set(T<RefractorTrophyItem>(), T<M.PrismLance>(), T<R.SpectrumRepeater>(), T<G.RefractionStaff>(), T<S.PrismWhip>());
			Set(T<RimeheartTrophyItem>(), T<M.Rimecleaver>(), T<R.HailstormRepeater>(), T<G.ShatterglassWand>(), T<S.FrostlingStaff>());
			Set(T<ArchivistTrophyItem>(), T<M.LexiconGlaive>(), T<R.QuillRepeater>(), T<G.UnfinishedManuscript>(), T<S.Erratum>());
			Set(T<HeraldTrophyItem>(), T<M.Starsplitter>(), T<R.AstrolabeRifle>(), T<G.OrreryStaff>(), T<S.StarlaceWhip>());
			Set(T<MimesisTrophyItem>(), T<M.Mirrorbreaker>(), 0, 0, T<S.ReflectionScepter>());
			Set(T<OriginalTrophyItem>(), T<M.TheFirstBlade>(), T<R.PrimordialBow>(), T<G.CodexOfFirsts>(), T<S.FirstSummoning>());
			Set(T<BurrowmotherTrophyItem>(), T<M.Clawpick>(), T<R.PebbleShotsling>(), T<G.GeodeWand>(), T<S.BurrowlingStaff>());
			Set(T<LanternkeeperTrophyItem>(), T<M.Wickblade>(), T<R.WispfireBow>(), T<G.WispLantern>(), T<S.KeepersCenser>());
			Set(T<ColossusTrophyItem>(), T<M.Mossmaul>(), T<R.Thornspitter>(), T<G.WildgrowthTome>(), T<S.MosslingStaff>());
			Set(T<MirrinTrophyItem>(), T<M.Riposte>(), T<R.DuelistsLongbow>(), T<G.FeintTome>(), T<S.SquiresBanner>());
			Set(T<ClockworkTrophyItem>(), T<M.Gearsaw>(), T<R.Escapement>(), T<G.ChronoSpark>(), T<S.ClockworkSentryRod>());
			Set(T<HeartbloomTrophyItem>(), T<M.Petalstorm>(), T<R.PollenCannon>(), T<G.BloomheartStaff>(), T<S.PodStaff>());
			Set(T<SovereignTrophyItem>(), T<M.KhopeshOfKings>(), T<R.SunbargeBow>(), T<G.BookOfTheDead>(), T<S.CanopicStaff>());
			Set(T<PenumbraTrophyItem>(), T<M.UmbraEdge>(), T<R.CoronaRifle>(), T<G.DuskflareTome>(), T<S.MothlightStaff>());
			Set(T<CartographerTrophyItem>(), T<M.Meridian>(), T<R.SextantGun>(), T<G.AtlasOfElsewhere>(), T<S.CompassRoseStaff>());
			Set(T<UnwrittenTrophyItem>(), T<M.Apotheosis>(), T<R.LastRites>(), T<G.ScriptureOfSilence>(), T<S.ChoirOfTheForsaken>());

			// Kindred pairs: weapons that belong together.
			Resonance.Add(T<M.Thornlash>(), T<M.Thornpike>(), Crit);
			Resonance.Add(T<M.Thornpike>(), T<M.Thornlash>(), Crit);
			Resonance.Add(T<M.Eventide>(), T<M.UmbraEdge>(), Haste);
			Resonance.Add(T<M.UmbraEdge>(), T<M.Eventide>(), Haste);
			Resonance.Add(T<M.Mirrorbreaker>(), T<M.Mirrorpike>(), Echo);
			Resonance.Add(T<M.Mirrorpike>(), T<M.Mirrorbreaker>(), Echo);
			Resonance.Add(T<M.TheFirstBlade>(), T<M.Apotheosis>(), Ignite);
			Resonance.Add(T<M.Apotheosis>(), T<M.TheFirstBlade>(), Ignite);
			Resonance.Add(T<M.Rimecleaver>(), T<R.FrostboreRifle>(), Frost);
			Resonance.Add(T<R.FrostboreRifle>(), T<M.Rimecleaver>(), Frost);
			Resonance.Add(T<M.Forgebrand>(), T<M.EmberRapier>(), Ignite);
			Resonance.Add(T<M.EmberRapier>(), T<M.Forgebrand>(), Ignite);
			Resonance.Add(T<M.EchoKnightsBlade>(), T<R.HollowLongbow>(), Haste);
			Resonance.Add(T<R.HollowLongbow>(), T<M.EchoKnightsBlade>(), Haste);
			Resonance.Add(T<R.Crescendo>(), T<R.Overture>(), Crit);
			Resonance.Add(T<R.Overture>(), T<R.Crescendo>(), Crit);
			Resonance.Add(T<G.Aria>(), T<G.Requiem>(), Shards);
			Resonance.Add(T<G.Requiem>(), T<G.Aria>(), Shards);
			Resonance.Add(T<S.Fortissimo>(), T<S.ConductorsBaton>(), Slots);
			Resonance.Add(T<G.LastWord>(), T<G.ScriptureOfSilence>(), Echo);
			Resonance.Add(T<G.ScriptureOfSilence>(), T<G.LastWord>(), Echo);

			// Enemy drops resonate with a material from the same place.
			Resonance.Add(T<G.TwigsnapWand>(), T<Heartwood>(), Vamp);
			Resonance.Add(T<M.ShamblersClub>(), T<GlowcapFiber>(), Haste);
			Resonance.Add(T<R.JackalFangs>(), T<MirageSilk>(), Volley);
			Resonance.Add(T<S.Wraithbell>(), T<EmberBronze>(), Slots);
			Resonance.Add(T<S.DroneRemote>(), T<CogAlloy>(), Slots);
			Resonance.Add(T<G.PhantomQuill>(), T<ArchiveFragment>(), Shards);
			Resonance.Add(T<G.Sunstaff>(), T<PharaohsGilt>(), Ignite);
			Resonance.Add(T<S.ShadeWhip>(), T<MirrorEssence>(), Echo);
		}

		// ------------------------------------------------------------------ boss checklist
		private void RegisterBossChecklist() {
			if (!ModLoader.TryGetMod("BossChecklist", out Mod bc) || bc.Version < new Version(1, 6)) {
				return;
			}
			void Log(string name, float weight, W6Boss id, object npcTypes, int spawnItem, int trophy, int bag) {
				bc.Call("LogBoss", Mod, name, weight, (Func<bool>)(() => Wave6Downed.Downed(id)), npcTypes, new Dictionary<string, object> {
					["spawnItems"] = spawnItem,
					["collectibles"] = new List<int> { trophy, bag },
					["spawnInfo"] = Mod.GetLocalization($"BossChecklist.{name}.SpawnInfo"),
					["despawnMessage"] = Mod.GetLocalization($"BossChecklist.{name}.Despawn"),
				});
			}
			Log(nameof(Burrowmother), 1.5f, W6Boss.Burrowmother, ModContent.NPCType<Burrowmother>(), T<WrigglingLure>(), T<BurrowmotherTrophyItem>(), T<BurrowmotherBag>());
			Log(nameof(Lanternkeeper), 4.5f, W6Boss.Lanternkeeper, ModContent.NPCType<Lanternkeeper>(), T<UnlitLantern>(), T<LanternkeeperTrophyItem>(), T<LanternkeeperBag>());
			Log(nameof(VerdantColossus), 5.8f, W6Boss.Colossus, ModContent.NPCType<VerdantColossus>(), T<MossyEffigy>(), T<ColossusTrophyItem>(), T<ColossusBag>());
			Log(nameof(SerMirrin), 6.8f, W6Boss.Mirrin, ModContent.NPCType<SerMirrin>(), T<DuelistsGauntlet>(), T<MirrinTrophyItem>(), T<MirrinBag>());
			Log("Clockwork", 8.5f, W6Boss.Clockwork, new List<int> { ModContent.NPCType<ClockworkTick>(), ModContent.NPCType<ClockworkTock>() },
				T<WindingKey>(), T<ClockworkTrophyItem>(), T<ClockworkBag>());
			Log(nameof(Heartbloom), 10.8f, W6Boss.Heartbloom, ModContent.NPCType<Heartbloom>(), T<WitheredBloom>(), T<HeartbloomTrophyItem>(), T<HeartbloomBag>());
			Log(nameof(DuneSovereign), 11.5f, W6Boss.Sovereign, ModContent.NPCType<DuneSovereign>(), T<CartoucheOfKings>(), T<SovereignTrophyItem>(), T<SovereignBag>());
			Log(nameof(Penumbra), 14f, W6Boss.Penumbra, ModContent.NPCType<Penumbra>(), T<SmokedGlass>(), T<PenumbraTrophyItem>(), T<PenumbraBag>());
			Log(nameof(Cartographer), 17.5f, W6Boss.Cartographer, ModContent.NPCType<Cartographer>(), T<UnchartedMap>(), T<CartographerTrophyItem>(), T<CartographerBag>());
			Log(nameof(TheUnwritten), 20f, W6Boss.Unwritten, ModContent.NPCType<TheUnwritten>(), T<UnansweredPrayer>(), T<UnwrittenTrophyItem>(), T<UnwrittenBag>());
		}
	}

	/// <summary>Adds the Expert accessories to the treasure bags of the eleven earlier bosses.</summary>
	public class OldBossBagAccessories : GlobalItem
	{
		private static Dictionary<int, int> map;

		public override void ModifyItemLoot(Item item, ItemLoot itemLoot) {
			map ??= new Dictionary<int, int> {
				[ModContent.ItemType<RootwardenBag>()] = ModContent.ItemType<HeartwoodSeed>(),
				[ModContent.ItemType<GloomcapBag>()] = ModContent.ItemType<SporeSac>(),
				[ModContent.ItemType<MatriarchBag>()] = ModContent.ItemType<MatriarchsVeil>(),
				[ModContent.ItemType<CinderbellBag>()] = ModContent.ItemType<CrackedBell>(),
				[ModContent.ItemType<CantorBag>()] = ModContent.ItemType<SirensHeart>(),
				[ModContent.ItemType<RefractorBag>()] = ModContent.ItemType<PrismCore>(),
				[ModContent.ItemType<RimeheartBag>()] = ModContent.ItemType<FrozenHeart>(),
				[ModContent.ItemType<ArchivistBag>()] = ModContent.ItemType<AnnotatedCodex>(),
				[ModContent.ItemType<HeraldBag>()] = ModContent.ItemType<HeraldsFeather>(),
				[ModContent.ItemType<MimesisBag>()] = ModContent.ItemType<HollowMirror>(),
				[ModContent.ItemType<OriginalBag>()] = ModContent.ItemType<FirstPage>(),
			};
			if (map.TryGetValue(item.type, out int accessory)) {
				itemLoot.Add(ItemDropRule.Common(accessory));
			}
		}
	}
}
