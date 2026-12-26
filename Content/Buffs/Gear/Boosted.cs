using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Buffs.Gear
{
	/// <summary>Lists the temporary boosts running in <see cref="StylePlayer"/>.</summary>
	public class Boosted : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			List<string> lines = new();
			foreach (var (stat, amount, until) in Main.LocalPlayer.GetModPlayer<StylePlayer>().Boosts) {
				bool flat = stat is Stat.Defense or Stat.Barrier or Stat.Life or Stat.Regen or Stat.Amount or Stat.Stacks or Stat.Crit;
				string value = (amount < 0f ? "" : "+") + (flat ? amount.ToString("0.#") : (amount * 100f).ToString("0") + "%");
				lines.Add(StyleTip.Text("Boost", value, StyleTip.Text("Stat." + stat), (until - Main.GameUpdateCount) / 60 + 1));
			}
			tip = string.Join("\n", lines);
		}
	}
}
