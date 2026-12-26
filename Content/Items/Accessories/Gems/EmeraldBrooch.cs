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
	/// <summary>Killing an enemy gives +2 life regeneration per second for 5s.</summary>
	public class EmeraldBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int growth;

		protected override void Update(Player p) {
			if (growth <= 0) return;
			growth--;
			p.lifeRegen += 4;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Real(target)) growth = 300;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Emerald, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
