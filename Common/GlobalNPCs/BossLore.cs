using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Spawn and death lines for the bosses that have no dialogue of their own
	/// (keys Mods.NotOriginal.NPCs.{Name}.Lore.Spawn / .Death). Bosses with their own Dialogue keep it.
	/// The residents think the player is the True God come back; they speak flatly, in their one function.
	/// </summary>
	public class BossLore : GlobalNPC
	{
		static readonly Dictionary<string, Color> Speakers = new Dictionary<string, Color> {
			["Rootwarden"] = new Color(140, 200, 110),
			["Burrowmother"] = new Color(190, 150, 110),
			["GloomcapSovereign"] = new Color(110, 160, 255),
			["MirageMatriarch"] = new Color(240, 210, 140),
			["Cinderbell"] = new Color(255, 150, 80),
			["VerdantColossus"] = new Color(120, 190, 90),
			["CantorOfTheDeep"] = new Color(110, 200, 230),
			["ClockworkTick"] = new Color(220, 180, 100),
			["ClockworkTock"] = new Color(200, 160, 90),
			["Refractor"] = new Color(230, 220, 255),
			["Rimeheart"] = new Color(170, 220, 255),
			["Heartbloom"] = new Color(255, 140, 180),
		};

		public override bool InstancePerEntity => true;
		bool spoke;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) =>
			lateInstantiation && entity.ModNPC != null && entity.ModNPC.Mod.Name == "NotOriginal" && Speakers.ContainsKey(entity.ModNPC.Name);

		void Say(NPC npc, string line) {
			string key = $"Mods.NotOriginal.NPCs.{npc.ModNPC.Name}.Lore.{line}";
			if (Main.netMode != NetmodeID.MultiplayerClient && Language.Exists(key)) {
				BossText.Say(key, Speakers[npc.ModNPC.Name]);
			}
		}

		public override void PostAI(NPC npc) {
			if (!spoke) {
				spoke = true;
				Say(npc, "Spawn");
			}
		}

		public override void OnKill(NPC npc) => Say(npc, "Death");
	}
}
