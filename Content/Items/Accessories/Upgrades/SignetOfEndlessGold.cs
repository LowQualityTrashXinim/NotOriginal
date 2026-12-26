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
	/// <summary>Signet of Endless Gold, made from the Dragon's Signet.</summary>
	public class SignetOfEndlessGold : DragonsSignet
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Cap => 18;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (hit.Crit && Main.rand.NextBool(6)) Pillar(p, target.Center, Pct(dmg, 1.2f), W5Style.Brass);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DragonsSignet>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
