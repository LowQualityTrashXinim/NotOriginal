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
	/// <summary>Ring of the Undertow, made from the Deepgem Ring.</summary>
	public class RingOfTheUndertow : DeepgemRing
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Restored => 5;

		protected override void MagicHit(Player p, NPC target, int dmg, bool ready) {
			if (ready && p.statMana >= p.statManaMax2 * 0.95f) Burst(p, target.Center, 6f, Pct(dmg, 0.6f), W5Style.Water);
			base.MagicHit(p, target, dmg, ready);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DeepgemRing>().AddIngredient(ItemID.SpectreBar, 8).AddIngredient(ModContent.ItemType<TempestFin>(), 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
