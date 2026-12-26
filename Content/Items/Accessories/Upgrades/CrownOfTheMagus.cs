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
	/// <summary>Crown of the Magus, made from the Astral Diadem.</summary>
	public class CrownOfTheMagus : AstralDiadem
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override float Cheaper => 0.15f;
		protected override float MagicBonus => 0.12f;
		int casts;

		public override void OnMana(Player p, Item item, int spent) {
			if (spent <= 0 || ++casts < 5) return;
			casts = 0;
			Mana(p, spent);
			List<NPC> near = Near(p.Center, 40f);
			if (near.Count > 0) Bolt(p, p.Top, near[0].Center, Pct(Weapon(p), 0.8f), W5Style.Star, 14f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AstralDiadem>().AddIngredient(ItemID.FragmentNebula, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
