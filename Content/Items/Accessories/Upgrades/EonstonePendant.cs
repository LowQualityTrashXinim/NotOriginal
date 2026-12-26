using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Eonstone Pendant, made from the Fossil Pendant.</summary>
	public class EonstonePendant : FossilPendant
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 6;

		protected override int Faster => 2;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			if (p.HasBuff<StillnessCooldown>()) return;
			p.AddBuff(ModContent.BuffType<StillnessCooldown>(), 900);
			foreach (NPC n in Near(p.Center, 20f)) {
				if (!Boss(n)) Status(n).root = 90;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FossilPendant>().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LihzahrdBrick, 40).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
