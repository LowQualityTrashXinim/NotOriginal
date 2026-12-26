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
	/// <summary>Wildgem Ring, made from the Sprigstone Ring.</summary>
	public class WildgemRing : SprigstoneRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Leaves => 2;
		protected override float Share => 0.5f;

		protected override void Shed(Player p, NPC target, int dmg) {
			base.Shed(p, target, dmg);
			target.AddBuff(BuffID.Poisoned, 300);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SprigstoneRing>().AddIngredient(ItemID.SoulofLight, 6).AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.JungleRose).AddTile(TileID.TinkerersWorkbench).Register();
			CreateRecipe().AddIngredient<SprigstoneRing>().AddIngredient(ItemID.SoulofLight, 6).AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.Emerald, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
