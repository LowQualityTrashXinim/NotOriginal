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
	/// <summary>Gravity Anchor, made from the Plumb Weight.</summary>
	public class GravityAnchor : PlumbWeight
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override float WeighChance => 0.34f;
		protected override float WeighedBonus => 0.1f;
		int rest;

		protected override void Update(Player p) {
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (rest > 0) return;
			rest = 180;
			Pull(target.Center, 12f, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PlumbWeight>().AddIngredient(ItemID.SoulofNight, 10).AddRecipeGroup("NotOriginal:AdamantiteBar", 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
