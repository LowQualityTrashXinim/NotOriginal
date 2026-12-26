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
	/// <summary>Nightsilver Choker, made from the Crescent Earring.</summary>
	public class NightsilverChoker : CrescentEarring
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int NightCrit => 10;
		protected virtual float Shard => 0.5f;
		int rest;

		protected override void Update(Player p) {
			base.Update(p);
			if (rest > 0) rest--;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (!hit.Crit || rest > 0 || !Night) return;
			rest = 24;
			Bolt(p, p.Center, target.Center, Pct(dmg, Shard, 20), W5Style.Lunar, 13f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrescentEarring>().AddIngredient(ItemID.SoulofNight, 12).AddIngredient(ItemID.CrystalShard, 15).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
