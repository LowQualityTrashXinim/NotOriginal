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
	/// <summary>Pendant of the Four Winds, made from the Pendant of Open Skies.</summary>
	public class PendantOfTheFourWinds : PendantOfOpenSkies
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override float Speed => 0.2f;
		protected override float AirBonus => 0.14f;
		int blade;

		protected override void Update(Player p) {
			base.Update(p);
			if (!Fast(p) || ++blade < 42) return;
			blade = 0;
			List<NPC> near = Near(p.Center, 30f);
			if (near.Count > 0) Bolt(p, p.Center, near[0].Center, Pct(Weapon(p), 0.7f), W5Style.Light, 14f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PendantOfOpenSkies>().AddIngredient(ItemID.FragmentVortex, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
