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
	/// <summary>Ring of Perfect Light, made from the Flawless Ring.</summary>
	public class RingOfPerfectLight : FlawlessRing
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Crit => 12;
		protected override float CritDamage => 0.25f;
		protected override float BeamShare => 0.7f;
		int focus;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetCritChance(DamageClass.Generic) += focus;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			base.OnHit(p, target, hit, dmg, proj);
			focus = hit.Crit ? 0 : Math.Min(30, focus + 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FlawlessRing>().AddIngredient(ItemID.FragmentSolar, 4).AddIngredient(ItemID.FragmentStardust, 4).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
