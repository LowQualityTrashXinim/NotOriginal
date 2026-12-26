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
	/// <summary>Pendant of Open Skies, made from the Skygem Pendant.</summary>
	public class PendantOfOpenSkies : SkygemPendant
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float Speed => 0.15f;
		protected override float AirBonus => 0.1f;
		/// <summary>5 pixels a tick is about 25 mph.</summary>
		protected static bool Fast(Player p) => p.velocity.LengthSquared() > 25f;

		protected override void Update(Player p) {
			base.Update(p);
			p.ModPlayerStats().WingUpTime += 0.25f;
		}

		public override bool Dodge(Player p, Player.HurtInfo info) => Fast(p) && Roll(0.08f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SkygemPendant>().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofFlight, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
