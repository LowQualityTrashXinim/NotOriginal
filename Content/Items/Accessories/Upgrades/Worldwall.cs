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
	/// <summary>Worldwall, made from the Bastille Shield.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class Worldwall : BastilleShield
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 16;

		protected override int Braced => 20;
		protected override int Linger => 3;
		protected override float Pulse => 1.2f;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (InStance && Attacker(info.DamageSource) is NPC n) Beam(p, p.Center, n.Center, Pct(Weapon(p), 2f), W5Style.Steel);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BastilleShield>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
