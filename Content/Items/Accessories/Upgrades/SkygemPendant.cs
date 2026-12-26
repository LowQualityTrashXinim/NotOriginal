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
	/// <summary>Skygem Pendant, made from the Galegem Pendant.</summary>
	public class SkygemPendant : GalegemPendant
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override float Speed => 0.12f;
		protected virtual float AirBonus => 0.08f;

		protected override void Update(Player p) {
			base.Update(p);
			if (p.velocity.Y != 0f) p.GetDamage(DamageClass.Generic) += AirBonus;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GalegemPendant>().AddIngredient(ItemID.SoulofFlight, 15).AddIngredient(ItemID.PixieDust, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
