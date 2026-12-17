using System;
using System.Collections.Generic;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Placeable;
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
		}
	}
}
