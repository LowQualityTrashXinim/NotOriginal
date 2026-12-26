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
	/// <summary>Packmaster's Horn, made from the Drover's Whistle.</summary>
	public class PackmastersHorn : DroversWhistle
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Flat => 9;
		protected override float SummonBonus => 0.08f;
		protected virtual int Slots => 1;

		protected override void Update(Player p) {
			base.Update(p);
			p.maxMinions += Slots;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DroversWhistle>().AddIngredient(ItemID.PygmyNecklace).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.UnicornHorn, 2).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
