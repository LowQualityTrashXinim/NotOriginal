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
	/// <summary>Astrologer's Pendant, made from the Oracle's Pendant.</summary>
	public class AstrologersPendant : OraclesPendant
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int MaxMana => 80;
		protected override int MagicCrit => 8;

		public override void Late(Player p) => p.GetDamage(DamageClass.Magic) += 0.01f * (p.statManaMax2 / 40);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OraclesPendant>().AddIngredient(ItemID.SpectreBar, 8).AddIngredient(ItemID.SoulofSight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
