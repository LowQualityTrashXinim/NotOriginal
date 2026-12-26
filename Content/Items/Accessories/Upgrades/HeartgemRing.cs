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
	/// <summary>Heartgem Ring, made from the Bloodgem Ring.</summary>
	public class HeartgemRing : BloodgemRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Healed => 2;

		protected override void Update(Player p) {
			base.Update(p);
			p.panic = true;
		}

		protected override void Drink(Player p, NPC.HitInfo hit, int life) => base.Drink(p, hit, life + (p.statLife < p.statLifeMax2 / 2 ? 2 : 0));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloodgemRing>().AddIngredient(ItemID.PanicNecklace).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.TinkerersWorkbench).Register();
			CreateRecipe().AddIngredient<BloodgemRing>().AddIngredient(ItemID.SoulofNight, 15).AddIngredient(ItemID.Ruby, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
