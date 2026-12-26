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
	/// <summary>Bastille Shield, made from the Citadel Shield.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class BastilleShield : CitadelShield
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 11;

		protected override int Braced => 14;
		protected virtual float Pulse => 0.7f;
		int pulse;

		protected override void Stance(Player p) {
			base.Stance(p);
			if (++pulse < 120 || Near(p.Center, 9f).Count == 0) return;
			pulse = 0;
			Burst(p, p.Center, 9f, Pct(Weapon(p), Pulse), W5Style.Steel, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CitadelShield>().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.TurtleShell).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
