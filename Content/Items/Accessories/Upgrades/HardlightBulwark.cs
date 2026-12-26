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
	/// <summary>Hardlight Bulwark, made from the Tungsten Bulwark.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class HardlightBulwark : TungstenBulwark
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;
		protected override int Defense => 4;

		protected override int Barrier => 20;
		protected virtual float FullBonus => 0.05f;

		public override void Late(Player p) {
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			if (a.barrierMax > 0f && a.barrier >= a.barrierMax - 0.5f) p.GetDamage(DamageClass.Generic) += FullBonus;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TungstenBulwark>().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Diamond, 3).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
