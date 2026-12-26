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
	/// <summary>Citadel Shield, made from the Rampart Kite.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class CitadelShield : RampartKite
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 8;

		protected override int Braced => 10;

		protected override void Update(Player p) {
			base.Update(p);
			p.noKnockback = true;
			p.fireWalk = true;
		}

		protected override void Stance(Player p) {
			base.Stance(p);
			p.endurance += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RampartKite>().AddIngredient(ItemID.ObsidianShield).AddRecipeGroup("NotOriginal:AdamantiteBar", 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
