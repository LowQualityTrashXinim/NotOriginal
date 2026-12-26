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
	/// <summary>Crescent Earring, made from the Moonsilver Earring.</summary>
	public class CrescentEarring : MoonsilverEarring
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int NightCrit => 8;

		protected override void AtNight(Player p) {
			base.AtNight(p);
			p.lifeRegen += 2;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MoonsilverEarring>().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.FallenStar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
