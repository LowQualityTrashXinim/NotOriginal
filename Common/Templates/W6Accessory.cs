using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// Wave 6 accessory base. Boss accessories are Expert-mode items; carrying that boss's trophy wakes a second bonus
	/// (+6% damage and +4 defense), shown in the tooltip with the trophy's icon.
	/// </summary>
	public abstract class W6Accessory : ModItem
	{
		protected virtual int Rarity => ItemRarityID.Expert;
		protected virtual int Value => Item.sellPrice(gold: 2);
		protected virtual bool Expert => false;
		protected virtual int TrophyType => 0;
		protected abstract void Set(Wave6Player w6, Wave5Player w5, AccessoryPlayer acc, Player player);

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Value;
			Item.expert = Expert;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			Set(player.GetModPlayer<Wave6Player>(), player.GetModPlayer<Wave5Player>(), player.GetModPlayer<AccessoryPlayer>(), player);
			if (TrophyType > 0 && Resonance.Owns(player, TrophyType)) {
				player.GetDamage(DamageClass.Generic) += 0.06f;
				player.statDefense += 4;
			}
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			if (TrophyType > 0) {
				bool on = Resonance.Owns(Main.LocalPlayer, TrophyType);
				tooltips.Add(new TooltipLine(Mod, "TrophyBonus", $"[i:{TrophyType}] " + Language.GetTextValue("Mods.NotOriginal.Misc.TrophyBonus")) {
					OverrideColor = on ? new Color(255, 210, 120) : new Color(130, 130, 140),
				});
			}
		}
	}
}
