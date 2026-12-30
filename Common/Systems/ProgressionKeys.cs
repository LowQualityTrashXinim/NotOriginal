using System;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Archivist;
using NotOriginal.Content.NPCs.Burrowmother;
using NotOriginal.Content.NPCs.Cantor;
using NotOriginal.Content.NPCs.Cartographer;
using NotOriginal.Content.NPCs.Cinderbell;
using NotOriginal.Content.NPCs.Clockwork;
using NotOriginal.Content.NPCs.DuneSovereign;
using NotOriginal.Content.NPCs.Gloomcap;
using NotOriginal.Content.NPCs.Heartbloom;
using NotOriginal.Content.NPCs.Herald;
using NotOriginal.Content.NPCs.Lanternkeeper;
using NotOriginal.Content.NPCs.Matriarch;
using NotOriginal.Content.NPCs.Penumbra;
using NotOriginal.Content.NPCs.Refractor;
using NotOriginal.Content.NPCs.Rimeheart;
using NotOriginal.Content.NPCs.Rootwarden;
using NotOriginal.Content.NPCs.SerMirrin;
using NotOriginal.Content.NPCs.VerdantColossus;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using Events = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using Invasions = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Common.Systems
{
	/// <summary>The mod bosses that act as progression keys: each has a material and a faction, and some open a biome gate.</summary>
	public enum Key
	{
		Rootwarden, Burrowmother, Gloomcap, Matriarch, Lanternkeeper, Cinderbell, Colossus, Mirrin, Cantor,
		Refractor, Rimeheart, Clockwork, Archivist, Heartbloom, Sovereign, Herald, Penumbra, Cartographer, Count
	}

	public static class ProgressionKeys
	{
		/// <summary>The boss NPC whose name stands for this key in messages and tooltips.</summary>
		public static int Boss(Key key) => key switch {
			Key.Rootwarden => ModContent.NPCType<Rootwarden>(),
			Key.Burrowmother => ModContent.NPCType<Burrowmother>(),
			Key.Gloomcap => ModContent.NPCType<GloomcapSovereign>(),
			Key.Matriarch => ModContent.NPCType<MirageMatriarch>(),
			Key.Lanternkeeper => ModContent.NPCType<Lanternkeeper>(),
			Key.Cinderbell => ModContent.NPCType<Cinderbell>(),
			Key.Colossus => ModContent.NPCType<VerdantColossus>(),
			Key.Mirrin => ModContent.NPCType<SerMirrin>(),
			Key.Cantor => ModContent.NPCType<CantorOfTheDeep>(),
			Key.Refractor => ModContent.NPCType<Refractor>(),
			Key.Rimeheart => ModContent.NPCType<Rimeheart>(),
			Key.Clockwork => ModContent.NPCType<ClockworkTick>(),
			Key.Archivist => ModContent.NPCType<Archivist>(),
			Key.Heartbloom => ModContent.NPCType<Heartbloom>(),
			Key.Sovereign => ModContent.NPCType<DuneSovereign>(),
			Key.Herald => ModContent.NPCType<StarfallHerald>(),
			Key.Penumbra => ModContent.NPCType<Penumbra>(),
			Key.Cartographer => ModContent.NPCType<Cartographer>(),
			_ => throw new ArgumentOutOfRangeException(nameof(key))
		};

		/// <summary>Every NPC that drops this key's loot: the boss, plus Tock for Tick &amp; Tock.</summary>
		public static int[] Drops(Key key) => key == Key.Clockwork
			? new[] { ModContent.NPCType<ClockworkTick>(), ModContent.NPCType<ClockworkTock>() }
			: new[] { Boss(key) };

		/// <summary>Display name for messages. Tick &amp; Tock share one key, so it gets its own text.</summary>
		public static string BossName(Key key) => key == Key.Clockwork
			? Language.GetTextValue("Mods.NotOriginal.Progression.ClockworkName")
			: Lang.GetNPCNameValue(Boss(key));

		public static bool Downed(Key key) => key switch {
			Key.Rootwarden => DownedBossSystem.downedRootwarden,
			Key.Burrowmother => Wave6Downed.Downed(W6Boss.Burrowmother),
			Key.Gloomcap => DownedBossSystem.downedGloomcap,
			Key.Matriarch => DownedBossSystem.downedMatriarch,
			Key.Lanternkeeper => Wave6Downed.Downed(W6Boss.Lanternkeeper),
			Key.Cinderbell => DownedBossSystem.downedCinderbell,
			Key.Colossus => Wave6Downed.Downed(W6Boss.Colossus),
			Key.Mirrin => Wave6Downed.Downed(W6Boss.Mirrin),
			Key.Cantor => DownedBossSystem.downedCantor,
			Key.Refractor => DownedBossSystem.downedRefractor,
			Key.Rimeheart => DownedBossSystem.downedRimeheart,
			Key.Clockwork => Wave6Downed.Downed(W6Boss.Clockwork),
			Key.Archivist => DownedBossSystem.downedArchivist,
			Key.Heartbloom => Wave6Downed.Downed(W6Boss.Heartbloom),
			Key.Sovereign => Wave6Downed.Downed(W6Boss.Sovereign),
			Key.Herald => DownedBossSystem.downedHerald,
			Key.Penumbra => Wave6Downed.Downed(W6Boss.Penumbra),
			Key.Cartographer => Wave6Downed.Downed(W6Boss.Cartographer),
			_ => false
		};

		/// <summary>The item that summons this key's boss.</summary>
		public static int SummonItem(Key key) => key switch {
			Key.Rootwarden => ModContent.ItemType<AncientAcorn>(),
			Key.Burrowmother => ModContent.ItemType<WrigglingLure>(),
			Key.Gloomcap => ModContent.ItemType<LuminousSporeBulb>(),
			Key.Matriarch => ModContent.ItemType<ShimmeringScarab>(),
			Key.Lanternkeeper => ModContent.ItemType<UnlitLantern>(),
			Key.Cinderbell => ModContent.ItemType<TarnishedClapper>(),
			Key.Colossus => ModContent.ItemType<MossyEffigy>(),
			Key.Mirrin => ModContent.ItemType<DuelistsGauntlet>(),
			Key.Cantor => ModContent.ItemType<SirenConch>(),
			Key.Refractor => ModContent.ItemType<PrismaticLens>(),
			Key.Rimeheart => ModContent.ItemType<FrigidLocket>(),
			Key.Clockwork => ModContent.ItemType<WindingKey>(),
			Key.Archivist => ModContent.ItemType<ForbiddenIndex>(),
			Key.Heartbloom => ModContent.ItemType<WitheredBloom>(),
			Key.Sovereign => ModContent.ItemType<CartoucheOfKings>(),
			Key.Herald => ModContent.ItemType<HeraldsBeacon>(),
			Key.Penumbra => ModContent.ItemType<SmokedGlass>(),
			Key.Cartographer => ModContent.ItemType<UnchartedMap>(),
			_ => -1
		};

		/// <summary>The item that opens this boss's own dimension, or -1 if it has none yet.</summary>
		public static int EntranceItem(Key key) => key switch {
			Key.Gloomcap => ModContent.ItemType<Content.Items.Dimensions.CapParasol>(),
			Key.Matriarch => ModContent.ItemType<Content.Items.Dimensions.MirageDoorknob>(),
			Key.Cinderbell => ModContent.ItemType<Content.Items.Dimensions.BelfryRope>(),
			Key.Cantor => ModContent.ItemType<Content.Items.Dimensions.ChoirBaton>(),
			Key.Archivist => ModContent.ItemType<Content.Items.Dimensions.LibraryCard>(),
			Key.Penumbra => ModContent.ItemType<Content.Items.Dimensions.DarkroomLantern>(),
			Key.Cartographer => ModContent.ItemType<Content.Items.Dimensions.BlankMap>(),
			_ => -1
		};

		/// <summary>What the boss's abandoned structure holds: the way into its dimension, or its summon item if it has none.</summary>
		public static int StructureItem(Key key) => EntranceItem(key) is > 0 and int entrance ? entrance : SummonItem(key);

		/// <summary>One line on how to summon the boss, e.g. "Use an Ancient Acorn on the forest surface by day."</summary>
		public static string SummonHint(Key key) => Language.GetTextValue("Mods.NotOriginal.Progression.SummonHint." + key);

		/// <summary>The boss's own material. Weapons made from it carry the boss's faction bonus.</summary>
		public static int Material(Key key) => key switch {
			Key.Rootwarden => ModContent.ItemType<Heartwood>(),
			Key.Burrowmother => ModContent.ItemType<Loamhide>(),
			Key.Gloomcap => ModContent.ItemType<GlowcapFiber>(),
			Key.Matriarch => ModContent.ItemType<MirageSilk>(),
			Key.Lanternkeeper => ModContent.ItemType<WispWax>(),
			Key.Cinderbell => ModContent.ItemType<EmberBronze>(),
			Key.Colossus => ModContent.ItemType<Thornhide>(),
			Key.Mirrin => ModContent.ItemType<ValorShard>(),
			Key.Cantor => ModContent.ItemType<SirenScale>(),
			Key.Refractor => ModContent.ItemType<PrismShard>(),
			Key.Rimeheart => ModContent.ItemType<RimeShard>(),
			Key.Clockwork => ModContent.ItemType<CogAlloy>(),
			Key.Archivist => ModContent.ItemType<ArchiveFragment>(),
			Key.Heartbloom => ModContent.ItemType<BloomCore>(),
			Key.Sovereign => ModContent.ItemType<PharaohsGilt>(),
			Key.Herald => ModContent.ItemType<StarlitPlume>(),
			Key.Penumbra => ModContent.ItemType<PenumbralSilk>(),
			Key.Cartographer => ModContent.ItemType<StarchartVellum>(),
			_ => -1
		};

		/// <summary>The faction's name for tooltips, e.g. "Corruption and Crimson".</summary>
		public static string FactionName(Key key) => Language.GetTextValue("Mods.NotOriginal.Progression.Factions." + key);

		/// <summary>Bestiary tags that make a creature part of this key's faction.</summary>
		public static IBestiaryInfoElement[] FactionTags(Key key) => key switch {
			Key.Rootwarden or Key.Mirrin => new IBestiaryInfoElement[] {
				Biomes.TheCorruption, Biomes.UndergroundCorruption, Biomes.CorruptDesert, Biomes.CorruptUndergroundDesert, Biomes.CorruptIce,
				Biomes.TheCrimson, Biomes.UndergroundCrimson, Biomes.CrimsonDesert, Biomes.CrimsonUndergroundDesert, Biomes.CrimsonIce
			},
			Key.Burrowmother or Key.Cinderbell => new IBestiaryInfoElement[] { Biomes.TheUnderworld },
			Key.Gloomcap => new IBestiaryInfoElement[] { Biomes.SurfaceMushroom, Biomes.UndergroundMushroom },
			Key.Matriarch or Key.Sovereign => new IBestiaryInfoElement[] { Biomes.Desert, Biomes.UndergroundDesert },
			Key.Lanternkeeper => new IBestiaryInfoElement[] { Times.NightTime },
			Key.Colossus => new IBestiaryInfoElement[] { Biomes.Jungle, Biomes.UndergroundJungle },
			Key.Heartbloom => new IBestiaryInfoElement[] { Biomes.Jungle, Biomes.UndergroundJungle, Biomes.TheTemple },
			Key.Cantor => new IBestiaryInfoElement[] { Biomes.Ocean },
			Key.Refractor => new IBestiaryInfoElement[] { Biomes.TheHallow, Biomes.UndergroundHallow, Biomes.HallowDesert, Biomes.HallowUndergroundDesert, Biomes.HallowIce },
			Key.Rimeheart => new IBestiaryInfoElement[] { Biomes.Snow, Biomes.UndergroundSnow, Invasions.FrostLegion, Invasions.FrostMoon },
			Key.Clockwork => new IBestiaryInfoElement[] { Invasions.Goblins, Invasions.Pirates, Invasions.Martian, Invasions.OldOnesArmy },
			Key.Archivist => new IBestiaryInfoElement[] { Biomes.TheDungeon },
			Key.Herald => new IBestiaryInfoElement[] { Biomes.Sky, Biomes.SolarPillar, Biomes.VortexPillar, Biomes.NebulaPillar, Biomes.StardustPillar },
			Key.Penumbra => new IBestiaryInfoElement[] { Events.Eclipse, Events.BloodMoon },
			Key.Cartographer => new IBestiaryInfoElement[] { Biomes.SolarPillar, Biomes.VortexPillar, Biomes.NebulaPillar, Biomes.StardustPillar, Biomes.Sky },
			_ => Array.Empty<IBestiaryInfoElement>()
		};
	}
}
