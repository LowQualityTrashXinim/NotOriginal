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
	/// <summary>Astral Diadem, made from the Archmage's Tiara.</summary>
	public class AstralDiadem : ArchmagesTiara
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override float Cheaper => 0.12f;
		protected override float MagicBonus => 0.1f;

		public override void Late(Player p) {
			if (p.statMana > p.statManaMax2 * 0.7f) p.GetDamage(DamageClass.Magic) += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchmagesTiara>().AddIngredient(ItemID.SpectreBar, 10).AddIngredient(ItemID.SoulofSight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
