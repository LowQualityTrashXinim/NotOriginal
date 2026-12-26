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
	/// <summary>Galvanic Shield, made from the Stormcopper Targe.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class GalvanicShield : StormcopperTarge
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 7;

		protected override int Zaps => 3;
		protected override float ZapShare => 0.9f;

		protected override void Update(Player p) {
			base.Update(p);
			p.noKnockback = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StormcopperTarge>().AddIngredient(ItemID.CobaltShield).AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.Wire, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
