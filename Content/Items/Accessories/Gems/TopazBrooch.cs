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
	/// <summary>Killing an enemy gives +10% attack speed for 4s.</summary>
	public class TopazBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		int quick;

		protected override void Update(Player p) {
			if (quick <= 0) return;
			quick--;
			p.GetAttackSpeed(DamageClass.Generic) += 0.1f;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) => quick = 240;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
