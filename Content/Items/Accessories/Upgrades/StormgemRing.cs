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
	/// <summary>Stormgem Ring, made from the Ring of Sudden Weather.</summary>
	public class StormgemRing : RingOfSuddenWeather
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float Haste => 0.06f;
		int sparks;

		protected override void Spark(Player p, NPC target, int dmg) {
			base.Spark(p, target, dmg);
			if (++sparks < 8) return;
			sparks = 0;
			List<NPC> near = Near(p.Center, 30f);
			for (int i = 0; i < Math.Min(3, near.Count); i++) Pillar(p, near[i].Center, Pct(Weapon(p), 1f), W5Style.Electric);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RingOfSuddenWeather>().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofMight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
