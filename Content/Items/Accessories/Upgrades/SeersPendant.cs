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
using NotOriginal.Content.Items.Accessories.Gems;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Seer's Pendant, made from the Sapphire Pendant.</summary>
	public class SeersPendant : SapphirePendant
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int MaxMana => 40;
		protected virtual int MagicCrit => 4;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetCritChance(DamageClass.Magic) += MagicCrit;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SapphirePendant>().AddIngredient(ItemID.Book, 5).AddIngredient(ItemID.FallenStar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
