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
	/// <summary>Every 10s, for the next 3s.</summary>
	public class GoldPocketDial : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int time;

		protected override void Update(Player p) {
			if (++time >= 780) time = 0;
			if (time < 600) return;
			p.GetAttackSpeed(DamageClass.Generic) += 0.12f;
			p.moveSpeed += 0.15f;
			if (time == 600 && Mine(p)) SoundEngine.PlaySound(SoundID.MaxMana, p.Center);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.Glass, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
