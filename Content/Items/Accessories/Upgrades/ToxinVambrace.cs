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
	/// <summary>Toxin Vambrace, made from the Patina Coil.</summary>
	public class ToxinVambrace : PatinaCoil
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Sickness => BuffID.Venom;
		protected override float SickBonus => 0.08f;
		protected virtual float BurstShare => 0.4f;

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Sick(target)) Burst(p, target.Center, 6f, Pct(Weapon(p), BurstShare, 20), W5Style.Spore);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PatinaCoil>().AddIngredient(ItemID.SpiderFang, 10).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
