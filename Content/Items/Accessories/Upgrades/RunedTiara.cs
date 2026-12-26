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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Runed Tiara, made from the Platinum Tiara.</summary>
	public class RunedTiara : PlatinumTiara
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override float Cheaper => 0.08f;
		protected virtual float MagicBonus => 0.05f;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetDamage(DamageClass.Magic) += MagicBonus;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PlatinumTiara>().AddIngredient(ItemID.Book, 5).AddIngredient(ItemID.Bone, 20).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
