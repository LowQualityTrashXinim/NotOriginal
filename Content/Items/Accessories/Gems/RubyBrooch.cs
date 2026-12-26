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
	/// <summary>While below 40% life.</summary>
	public class RubyBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		static bool Low(Player p) => p.statLife < p.statLifeMax2 * 0.4f;

		protected override void Update(Player p) {
			if (Low(p)) p.GetDamage(DamageClass.Generic) += 0.12f;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Low(p) && Real(target)) Heal(p, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ruby, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
