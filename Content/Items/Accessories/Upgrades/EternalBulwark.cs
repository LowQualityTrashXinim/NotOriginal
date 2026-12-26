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
	/// <summary>Eternal Bulwark, made from the Sanctum Bulwark.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class EternalBulwark : SanctumBulwark
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 13;

		protected override int Barrier => 90;
		protected override float FullBonus => 0.13f;

		protected override void Update(Player p) {
			base.Update(p);
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			a.barrierDelay = Math.Min(a.barrierDelay, 210);
		}

		public override void Late(Player p) {
			base.Late(p);
			if (p.GetModPlayer<AegisPlayer>().barrier < 1f) p.endurance += 0.12f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SanctumBulwark>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
