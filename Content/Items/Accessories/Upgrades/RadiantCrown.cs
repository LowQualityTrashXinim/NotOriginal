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
	/// <summary>Radiant Crown, made from the Imperial Crown.</summary>
	public class RadiantCrown : ImperialCrown
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 7;

		protected override float Damage => 0.08f;
		protected override int Crit => 8;
		protected override int Vigor => 45;
		protected override int Gems => 4;

		protected override void Update(Player p) {
			base.Update(p);
			p.moveSpeed += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ImperialCrown>().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ModContent.ItemType<BulbPetal>(), 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
