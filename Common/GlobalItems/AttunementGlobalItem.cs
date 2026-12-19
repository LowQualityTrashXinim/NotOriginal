using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Lists the player's unlocked Attunement perks on every weapon of this mod, lit when switched on.</summary>
	public class AttunementGlobalItem : GlobalItem
	{
		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			if (item.ModItem?.Mod != Mod || item.damage <= 0) {
				return;
			}
			AttunementPlayer ap = Main.LocalPlayer.GetModPlayer<AttunementPlayer>();
			for (int i = 0; i < (int)Line.Count; i++) {
				if (!ap.unlocked[i]) {
					continue;
				}
				Line line = (Line)i;
				string text = Language.GetTextValue("Mods.NotOriginal.Progression.Lines.Attuned",
					Language.GetTextValue("Mods.NotOriginal.Progression.Lines." + line + ".Perk"));
				tooltips.Add(new TooltipLine(Mod, "Attuned" + line, text) {
					OverrideColor = ap.enabled[i] ? LineAnnouncements.LineColor(line) : new Color(130, 130, 140)
				});
			}
		}
	}
}
