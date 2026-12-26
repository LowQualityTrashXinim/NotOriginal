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
	/// <summary>Ring of Sudden Weather, made from the Sparkgem Ring.</summary>
	public class RingOfSuddenWeather : SparkgemRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int OneIn => 6;
		protected override float Share => 0.6f;

		protected override void Spark(Player p, NPC target, int dmg) {
			base.Spark(p, target, dmg);
			List<NPC> near = Near(target.Center, 18f, target.whoAmI);
			if (near.Count > 0) Beam(p, target.Center, near[0].Center, Pct(dmg, Share), W5Style.Electric);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SparkgemRing>().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.SoulofFlight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
