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
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Brawler's Cestus, made from the Iron Knuckle.</summary>
	public class BrawlersCestus : IronKnuckle
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override float MeleeBonus => 0.08f;
		protected virtual int Every => 6;
		protected virtual float Punch => 0.6f;
		int punches;

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!Is(hit.DamageType, DamageClass.Melee) || ++punches < Every) return;
			punches = 0;
			Burst(p, target.Center, 5f, Pct(dmg, Punch, 12), W5Style.Steel, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<IronKnuckle>().AddIngredient(ItemID.HellstoneBar, 10).AddIngredient(ItemID.Leather, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
