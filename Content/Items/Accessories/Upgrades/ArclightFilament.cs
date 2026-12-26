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
	/// <summary>Arclight Filament, made from the Incandescent Coil.</summary>
	public class ArclightFilament : IncandescentCoil
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float Cap => 0.18f;

		protected override void Update(Player p) {
			base.Update(p);
			if (Full) p.GetAttackSpeed(DamageClass.Generic) += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<IncandescentCoil>().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofFright, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
