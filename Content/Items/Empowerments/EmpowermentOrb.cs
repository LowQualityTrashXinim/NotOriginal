using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Items.Empowerments
{
	/// <summary>
	/// Dropped by every boss. Use it (left-click) to raise your power by 1, up to 12; at 12 it overempowers you instead
	/// (+1 power for 10 minutes; using another refreshes it). Right-click it in the inventory for a random Empowerment.
	/// </summary>
	public class EmpowermentOrb : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useTime = Item.useAnimation = 30;
			Item.UseSound = SoundID.Item4;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.sellPrice(gold: 1);
		}

		int refused;

		/// <summary>Below 12 power, it only works if you have defeated a boss you hadn't beaten when you last raised it.</summary>
		public override bool CanUseItem(Player player) {
			EmpowermentPlayer e = player.GetModPlayer<EmpowermentPlayer>();
			if (e.power >= EmpowermentPlayer.MaxPower || e.power < e.PowerLimit) {
				return true;
			}
			if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - refused > 60) {
				refused = (int)Main.GameUpdateCount;
				CombatText.NewText(player.Hitbox, new Color(255, 120, 110), Language.GetTextValue("Mods.NotOriginal.Empowerment.NeedBoss"));
			}
			return false;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) {
				return true;
			}
			EmpowermentPlayer e = player.GetModPlayer<EmpowermentPlayer>();
			if (e.power < EmpowermentPlayer.MaxPower) {
				e.power++;
				CombatText.NewText(player.Hitbox, new Color(210, 150, 255), Language.GetTextValue("Mods.NotOriginal.Empowerment.PowerUp", e.power), true);
			}
			else {
				player.AddBuff(ModContent.BuffType<Overempowered>(), 60 * 60 * 10);
				CombatText.NewText(player.Hitbox, new Color(255, 210, 110), Language.GetTextValue("Mods.NotOriginal.Empowerment.Overpower"), true);
			}
			return true;
		}

		public override bool CanRightClick() => true;

		public override void RightClick(Player player) {
			player.QuickSpawnItem(player.GetSource_OpenItem(Type), Roll());
		}

		/// <summary>A random Empowerment: tier 1 is 6 times and tier 2 is 3 times as likely as tier 3.</summary>
		static int Roll() {
			List<(int type, int weight)> pool = new List<(int, int)>();
			int total = 0;
			foreach (Empowerment e in ModContent.GetContent<Empowerment>()) {
				int w = e.Cost switch { 1 => 6, 2 => 3, _ => 1 };
				pool.Add((e.Type, w));
				total += w;
			}
			int roll = Main.rand.Next(total);
			foreach (var (type, w) in pool) {
				if ((roll -= w) < 0) return type;
			}
			return pool[0].type;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			EmpowermentPlayer e = Main.LocalPlayer.GetModPlayer<EmpowermentPlayer>();
			tooltips.Add(new TooltipLine(Mod, "EmpPower", Language.GetTextValue("Mods.NotOriginal.Empowerment.Power", e.Used, e.Capacity)) { OverrideColor = Color.Gray });
			if (e.power < EmpowermentPlayer.MaxPower) {
				tooltips.Add(new TooltipLine(Mod, "EmpLimit", Language.GetTextValue("Mods.NotOriginal.Empowerment.Limit", e.power, e.PowerLimit)) { OverrideColor = e.power < e.PowerLimit ? new Color(140, 255, 150) : new Color(255, 120, 110) });
			}
		}
	}
}
