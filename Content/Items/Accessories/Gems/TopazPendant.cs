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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>+5% movement speed.</summary>
	public class TopazPendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int rush;

		protected override void Update(Player p) {
			p.moveSpeed += 0.05f;
			if (rush <= 0) return;
			rush--;
			p.moveSpeed += 0.25f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) => rush = 180;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
