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
	/// <summary>Archmage's Tiara, made from the Runed Tiara.</summary>
	public class ArchmagesTiara : RunedTiara
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override float Cheaper => 0.1f;
		protected override float MagicBonus => 0.08f;

		protected override void Update(Player p) {
			base.Update(p);
			p.manaFlower = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RunedTiara>().AddIngredient(ItemID.ManaFlower).AddIngredient(ItemID.SoulofLight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
