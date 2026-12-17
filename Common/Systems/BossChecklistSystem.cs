using System;
using System.Collections.Generic;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.NPCs.Archivist;
using NotOriginal.Content.NPCs.Cantor;
using NotOriginal.Content.NPCs.Gloomcap;
using NotOriginal.Content.NPCs.Cinderbell;
using NotOriginal.Content.NPCs.Herald;
using NotOriginal.Content.NPCs.Matriarch;
using NotOriginal.Content.NPCs.Original;
using NotOriginal.Content.NPCs.Refractor;
using NotOriginal.Content.NPCs.Rimeheart;
using NotOriginal.Content.NPCs.Mimesis;
using NotOriginal.Content.NPCs.Rootwarden;

namespace NotOriginal.Common.Systems
{
	/// <summary>Registers both bosses with Boss Checklist when it is installed. Boss Checklist is optional.</summary>
	public class BossChecklistSystem : ModSystem
	{
		public override void PostSetupContent() {
			if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist) || bossChecklist.Version < new Version(1, 6)) {
				return;
			}

			// Vanilla weights: King Slime 1, Eye of Cthulhu 2, Moon Lord 18. Rootwarden comes first; Mimesis right after Moon Lord.
			bossChecklist.Call("LogBoss", Mod, nameof(Rootwarden), 0.5f,
				(Func<bool>)(() => DownedBossSystem.downedRootwarden),
				ModContent.NPCType<Rootwarden>(),
				new Dictionary<string, object> {
					["spawnItems"] = ModContent.ItemType<AncientAcorn>(),
					["collectibles"] = new List<int> { ModContent.ItemType<RootwardenTrophyItem>(), ModContent.ItemType<RootwardenBag>() },
					["spawnInfo"] = Mod.GetLocalization("BossChecklist.Rootwarden.SpawnInfo"),
					["despawnMessage"] = Mod.GetLocalization("BossChecklist.Rootwarden.Despawn"),
				});

			bossChecklist.Call("LogBoss", Mod, nameof(Mimesis), 18.5f,
				(Func<bool>)(() => DownedBossSystem.downedMimesis),
				ModContent.NPCType<Mimesis>(),
				new Dictionary<string, object> {
					["spawnItems"] = new List<int> { ModContent.ItemType<MirrorSigil>(), ModContent.ItemType<AltarOfReflectionItem>() },
					["collectibles"] = new List<int> { ModContent.ItemType<MimesisTrophyItem>(), ModContent.ItemType<MimesisBag>() },
					["spawnInfo"] = Mod.GetLocalization("BossChecklist.Mimesis.SpawnInfo"),
					["despawnMessage"] = Mod.GetLocalization("BossChecklist.Mimesis.Despawn"),
				});

			// Wave 2. Weights: Eye of Cthulhu 2, Wall of Flesh 6, Queen Slime 7, Plantera 10, Golem 11.
			Log(bossChecklist, nameof(GloomcapSovereign), 2.5f, () => DownedBossSystem.downedGloomcap, ModContent.NPCType<GloomcapSovereign>(),
				ModContent.ItemType<LuminousSporeBulb>(), ModContent.ItemType<GloomcapTrophyItem>(), ModContent.ItemType<GloomcapBag>());
			Log(bossChecklist, nameof(CantorOfTheDeep), 6.5f, () => DownedBossSystem.downedCantor, ModContent.NPCType<CantorOfTheDeep>(),
				ModContent.ItemType<SirenConch>(), ModContent.ItemType<CantorTrophyItem>(), ModContent.ItemType<CantorBag>());
			Log(bossChecklist, nameof(Archivist), 10.5f, () => DownedBossSystem.downedArchivist, ModContent.NPCType<Archivist>(),
				ModContent.ItemType<ForbiddenIndex>(), ModContent.ItemType<ArchivistTrophyItem>(), ModContent.ItemType<ArchivistBag>());

			// Wave 3. Weights: Skeletron 5, Wall of Flesh 6, mechs 8-10, Plantera 10, Golem 11, Lunatic Cultist 13.
			Log(bossChecklist, nameof(Cinderbell), 5.5f, () => DownedBossSystem.downedCinderbell, ModContent.NPCType<Cinderbell>(),
				ModContent.ItemType<TarnishedClapper>(), ModContent.ItemType<CinderbellTrophyItem>(), ModContent.ItemType<CinderbellBag>());
			Log(bossChecklist, nameof(Rimeheart), 9.5f, () => DownedBossSystem.downedRimeheart, ModContent.NPCType<Rimeheart>(),
				ModContent.ItemType<FrigidLocket>(), ModContent.ItemType<RimeheartTrophyItem>(), ModContent.ItemType<RimeheartBag>());
			Log(bossChecklist, nameof(StarfallHerald), 12.5f, () => DownedBossSystem.downedHerald, ModContent.NPCType<StarfallHerald>(),
				ModContent.ItemType<HeraldsBeacon>(), ModContent.ItemType<HeraldTrophyItem>(), ModContent.ItemType<HeraldBag>());

			// Wave 4. Weights: Eater of Worlds/Brain 3, Queen Slime 7, Mimesis 18.5.
			Log(bossChecklist, nameof(MirageMatriarch), 3.5f, () => DownedBossSystem.downedMatriarch, ModContent.NPCType<MirageMatriarch>(),
				ModContent.ItemType<ShimmeringScarab>(), ModContent.ItemType<MatriarchTrophyItem>(), ModContent.ItemType<MatriarchBag>());
			Log(bossChecklist, nameof(Refractor), 7.5f, () => DownedBossSystem.downedRefractor, ModContent.NPCType<Refractor>(),
				ModContent.ItemType<PrismaticLens>(), ModContent.ItemType<RefractorTrophyItem>(), ModContent.ItemType<RefractorBag>());
			Log(bossChecklist, nameof(TheOriginal), 19f, () => DownedBossSystem.downedOriginal, ModContent.NPCType<TheOriginal>(),
				ModContent.ItemType<BlankPage>(), ModContent.ItemType<OriginalTrophyItem>(), ModContent.ItemType<OriginalBag>());
		}

		private void Log(Mod bossChecklist, string name, float weight, Func<bool> downed, int npcType, int spawnItem, int trophy, int bag) {
			bossChecklist.Call("LogBoss", Mod, name, weight, downed, npcType,
				new Dictionary<string, object> {
					["spawnItems"] = spawnItem,
					["collectibles"] = new List<int> { trophy, bag },
					["spawnInfo"] = Mod.GetLocalization($"BossChecklist.{name}.SpawnInfo"),
					["despawnMessage"] = Mod.GetLocalization($"BossChecklist.{name}.Despawn"),
				});
		}
	}
}
