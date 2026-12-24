using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Roguelike;

namespace NotOriginal.Content.Items.Roguelike
{
	/// <summary>Given for beating a depth's boss in a roguelike run. Using it rebuilds the world one depth deeper.</summary>
	public class DescentSigil : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = 1;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = 45;
			Item.useAnimation = 45;
			Item.consumable = true;
			Item.rare = ItemRarityID.Purple;
			Item.value = 0;
		}

		public override bool CanUseItem(Player player) => RunSystem.Active && RunSystem.State == RunSystem.BossState.Defeated;

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) SoundEngine.PlaySound(SoundID.Item119, player.Center);
			if (Main.netMode != NetmodeID.MultiplayerClient) RunSystem.Descend();
			return true;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			if (!RunSystem.Active) return;
			bool last = RunSystem.Depth >= RunDatabase.LastDepth;
			string next = last ? Language.GetTextValue("Mods.NotOriginal.Roguelike.NewRun")
				: Language.GetTextValue("Mods.NotOriginal.Roguelike.NextDepth", RunSystem.Depth + 1, Lang.GetNPCNameValue(RunDatabase.BossAt(RunSystem.Depth + 1).Npc.Type));
			tooltips.Add(new TooltipLine(Mod, "Next", next) { OverrideColor = new Color(220, 180, 255) });
		}
	}
}
