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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>After 12s without being hit, the next hit deals 35% less damage to you.</summary>
	public class DiamondPendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 2;

		int calm;

		protected override void Update(Player p) => calm++;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (calm >= 720) m.FinalDamage *= 0.65f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) => calm = 0;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Diamond, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
