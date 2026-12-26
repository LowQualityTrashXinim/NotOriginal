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
using NotOriginal.Content.Items.Accessories.Gems;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Resin Pendant, made from the Amber Pendant.</summary>
	public class ResinPendant : AmberPendant
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Faster => 3;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			foreach (NPC n in Near(p.Center, 12f)) Marks(n).weighed = 120;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AmberPendant>().AddIngredient(ItemID.BeeWax, 10).AddIngredient(ItemID.Amber, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
