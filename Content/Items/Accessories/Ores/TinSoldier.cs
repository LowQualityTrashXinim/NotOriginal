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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>Every 3s, a tin shot homes in on the nearest enemy within 25 tiles, dealing 30% weapon damage (at least 10).</summary>
	public class TinSoldier : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int reload;

		protected override void Update(Player p) {
			if (++reload < 180 || !Mine(p)) return;
			List<NPC> near = Near(p.Center, 25f);
			if (near.Count == 0) return;
			reload = 0;
			Bolt(p, p.Top, near[0].Center, Pct(Weapon(p), 0.3f, 10), W5Style.Steel);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TinBar, 10).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
