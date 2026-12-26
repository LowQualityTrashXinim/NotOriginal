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
	/// <summary>Flawless Ring, made from the Brilliant Ring.</summary>
	public class FlawlessRing : BrilliantRing
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Crit => 10;
		protected override float CritDamage => 0.18f;
		protected override float BeamShare => 0.55f;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetArmorPenetration(DamageClass.Generic) += 8;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BrilliantRing>().AddIngredient(ItemID.EyeoftheGolem).AddIngredient(ItemID.Diamond, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
