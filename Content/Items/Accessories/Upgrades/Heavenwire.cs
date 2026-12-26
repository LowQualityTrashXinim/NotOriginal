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
	/// <summary>Heavenwire, made from the Tesla Regalia.</summary>
	public class Heavenwire : TeslaRegalia
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Every => 3;
		protected override int Arcs => 4;
		protected override float ArcShare => 0.8f;
		protected override float ChargedBonus => 0.15f;

		protected override void Arc(Player p, NPC target, int dmg) {
			base.Arc(p, target, dmg);
			Pillar(p, target.Center, Pct(dmg, 1.2f), W5Style.Electric);
			OnArc(target);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TeslaRegalia>().AddIngredient(ItemID.FragmentVortex, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
