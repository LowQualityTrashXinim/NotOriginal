using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using G = NotOriginal.Content.Items.Weapons.Magic;
using M = NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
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
using NotOriginal.Content.NPCs.Unwritten;
using NotOriginal.Content.NPCs.VerdantColossus;
using R = NotOriginal.Content.Items.Weapons.Ranged;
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
			A<Rootwarden>(p => p.ZoneOverworldHeight);
			A<GloomcapSovereign>(p => p.ZoneGlowshroom);
			A<MirageMatriarch>(p => p.ZoneDesert || p.ZoneUndergroundDesert || Dimensions.MirageHallSystem.Active);
			A<Cinderbell>(p => p.ZoneUnderworldHeight);
			A<CantorOfTheDeep>(p => p.ZoneBeach);
			A<Refractor>(p => p.ZoneHallow);
			A<Rimeheart>(p => p.ZoneSnow);
			A<Archivist>(p => p.ZoneDungeon);
			A<StarfallHerald>(p => p.ZoneSkyHeight || p.ZoneOverworldHeight);
			// Wave 6 bosses.
			A<Burrowmother>(Underground);
			A<Lanternkeeper>(p => p.ZoneOverworldHeight);
			A<VerdantColossus>(p => p.ZoneJungle);
			A<SerMirrin>(Underground);
			A<Heartbloom>(p => p.ZoneJungle);
			A<DuneSovereign>(p => p.ZoneDesert || p.ZoneUndergroundDesert);
		}

		// Resonance links moved to ResonanceLinks.cs.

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
}
