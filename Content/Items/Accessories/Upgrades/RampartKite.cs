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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Rampart Kite, made from the Iron Kite Shield.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class RampartKite : IronKiteShield
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;
		protected override int Defense => 5;

		protected override int Braced => 8;

		protected override void Stance(Player p) {
			base.Stance(p);
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<IronKiteShield>().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.Bone, 25).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
