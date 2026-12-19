using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Configs;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.GlobalItems
{
	/// <summary>Faction bonus on direct weapon hits, and the tooltip line that names it.</summary>
	public class FactionGlobalItem : GlobalItem
	{
		static readonly Color LineColor = new Color(150, 230, 120);

		public override void ModifyHitNPC(Item item, Player player, NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= FactionSystem.Multiplier(item.type, target);
		}

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips) {
			uint keys = FactionSystem.ItemKeys(item.type);
			int bonus = ProgressionConfig.Instance.FactionBonus;
			if (keys == 0 || bonus <= 0) {
				return;
			}
			for (int k = 0; k < (int)Key.Count; k++) {
				if ((keys & (1u << k)) != 0) {
					string text = Language.GetTextValue("Mods.NotOriginal.Progression.FactionLine",
						ProgressionKeys.BossName((Key)k), bonus, ProgressionKeys.FactionName((Key)k));
					tooltips.Add(new TooltipLine(Mod, "Faction" + (Key)k, text) { OverrideColor = LineColor });
				}
			}
		}
	}
}
