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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>Getting hit gives +6 defense for 4s.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class PlatinumRondache : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 5;

		protected virtual int Guard => 6;
		protected virtual int GuardTime => 240;
		int guard;

		protected override void Update(Player p) {
			if (guard <= 0) return;
			guard--;
			p.statDefense += Guard;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) => guard = GuardTime;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
