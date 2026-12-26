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
	/// <summary>Marshal's Clarion, made from the Packmaster's Horn.</summary>
	public class MarshalsClarion : PackmastersHorn
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Flat => 13;
		protected override float SummonBonus => 0.12f;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			if (IsMinion(proj) && Main.rand.NextBool(12)) Bolt(p, target.Center, target.Center - Vector2.UnitY, Pct(dmg, 0.6f, 15), W5Style.Bone);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PackmastersHorn>().AddIngredient(ItemID.SpookyWood, 60).AddIngredient(ItemID.Ectoplasm, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
