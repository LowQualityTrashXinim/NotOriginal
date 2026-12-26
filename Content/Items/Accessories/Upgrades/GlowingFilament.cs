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
	/// <summary>Glowing Filament, made from the Tungsten Filament.</summary>
	public class GlowingFilament : TungstenFilament
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override float Cap => 0.12f;
		protected virtual int Flame => BuffID.OnFire;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (Full) target.AddBuff(Flame, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TungstenFilament>().AddIngredient(ItemID.HellstoneBar, 12).AddIngredient(ItemID.Glass, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
