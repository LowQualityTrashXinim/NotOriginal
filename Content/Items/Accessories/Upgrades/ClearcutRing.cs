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
using NotOriginal.Content.Items.Accessories.Gems;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Clearcut Ring, made from the Diamond Ring.</summary>
	public class ClearcutRing : DiamondRing
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Crit => 5;
		protected virtual float CritDamage => 0.08f;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) => m.CritDamage += CritDamage;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DiamondRing>().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Diamond, 4).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
