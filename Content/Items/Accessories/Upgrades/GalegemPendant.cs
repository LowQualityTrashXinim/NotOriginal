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
	/// <summary>Galegem Pendant, made from the Emerald Pendant.</summary>
	public class GalegemPendant : EmeraldPendant
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override float Speed => 0.1f;

		protected override void Update(Player p) {
			base.Update(p);
			p.jumpSpeedBoost += 1.2f;
			p.GetJumpState(ExtraJump.CloudInABottle).Enable();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmeraldPendant>().AddIngredient(ItemID.CloudinaBottle).AddIngredient(ItemID.Feather, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
