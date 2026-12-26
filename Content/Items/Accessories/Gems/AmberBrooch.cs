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
	/// <summary>Every 4s, an insect flies out at an enemy within 25 tiles, dealing 40% weapon damage (at least 9).</summary>
	public class AmberBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual int Wait => 240;
		protected virtual int Insects => 1;
		protected virtual float Share => 0.4f;
		protected virtual int Bug => ProjectileID.Bee;
		int time;

		protected override void Update(Player p) {
			if (++time < Wait || !Mine(p) || Near(p.Center, 25f).Count == 0) return;
			time = 0;
			for (int i = 0; i < Insects; i++) Fire(p, Bug, p.Center, Main.rand.NextVector2CircularEdge(4f, 4f), Pct(Weapon(p), Share, 9));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amber, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
