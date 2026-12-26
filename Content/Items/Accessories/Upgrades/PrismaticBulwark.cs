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
	/// <summary>Prismatic Bulwark, made from the Hardlight Bulwark.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class PrismaticBulwark : HardlightBulwark
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 6;

		protected override int Barrier => 35;
		protected override float FullBonus => 0.08f;

		protected override void Update(Player p) {
			base.Update(p);
			p.longInvince = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HardlightBulwark>().AddIngredient(ItemID.CrossNecklace).AddIngredient(ItemID.CrystalShard, 20).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
