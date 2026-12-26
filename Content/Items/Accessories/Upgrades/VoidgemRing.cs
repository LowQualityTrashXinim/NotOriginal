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
	/// <summary>Voidgem Ring, made from the Duskgem Ring.</summary>
	public class VoidgemRing : DuskgemRing
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Every => 5;
		protected override float Share => 0.6f;

		protected override void Shoot(Player p, NPC target, int dmg, float off) {
			Bolt(p, p.Center, p.Center + (target.Center - p.Center).RotatedBy(off * 3f), dmg, W5Style.Void, 12f);
			target.AddBuff(BuffID.ShadowFlame, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DuskgemRing>().AddIngredient(ItemID.SoulofNight, 12).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
