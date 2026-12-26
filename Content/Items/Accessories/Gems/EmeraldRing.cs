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
	/// <summary>Hitting an enemy has a 1 in 7 chance to release a homing leaf, dealing 50% of the hit's damage.</summary>
	public class EmeraldRing : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int OneIn => 7;
		protected virtual int Leaves => 1;
		protected virtual float Share => 0.5f;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Main.rand.NextBool(OneIn)) Shed(p, target, dmg);
		}

		protected virtual void Shed(Player p, NPC target, int dmg) {
			for (int i = 0; i < Leaves; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit(), Pct(dmg, Share, 8), W5Style.Leaf, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Emerald, 6).AddIngredient(ItemID.SilverBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Emerald, 6).AddIngredient(ItemID.TungstenBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
