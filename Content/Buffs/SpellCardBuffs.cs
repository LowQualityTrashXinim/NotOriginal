using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Content.Buffs
{
	/// <summary>The shared spell card cooldown. Every card checks it; it clears when you die.</summary>
	public class SpellCooldown : AccessoryCooldown { }

	/// <summary>Shows every timed spell card effect on the player in one icon.</summary>
	public class CardCharm : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = false;
		}

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			CardPlayer c = Main.LocalPlayer.GetModPlayer<CardPlayer>();
			List<string> lines = new List<string>();
			for (int i = 0; i < (int)CardFx.Count; i++) {
				if (c.timer[i] > 0) {
					string name = Language.GetTextValue("Mods.NotOriginal.Misc.CardFx." + (CardFx)i);
					lines.Add($"{name} ({c.timer[i] / 60 + 1}s)");
				}
			}
			tip = lines.Count == 0 ? tip : string.Join("\n", lines);
		}
	}
}
