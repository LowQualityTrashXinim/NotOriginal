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
	/// <summary>Hitting an enemy has a 1 in 8 chance to spark, dealing 40% of the hit's damage to enemies within 5 tiles.</summary>
	public class TopazRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int OneIn => 8;
		protected virtual float Share => 0.4f;
		protected virtual float Size => 5f;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Main.rand.NextBool(OneIn)) Spark(p, target, dmg);
		}

		protected virtual void Spark(Player p, NPC target, int dmg) => Burst(p, target.Center, Size, Pct(dmg, Share, 8), W5Style.Electric);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.CopperBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.TinBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
