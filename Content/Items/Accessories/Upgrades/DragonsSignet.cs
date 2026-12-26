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
	/// <summary>Dragon's Signet, made from the Tycoon's Signet.</summary>
	public class DragonsSignet : TycoonsSignet
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Cap => 14;
		protected override int CoinsPerPercent => 10;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Mine(p) && p.BuyItem(Item.buyPrice(silver: 50))) m.FinalDamage *= 0.88f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TycoonsSignet>().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofFright, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
