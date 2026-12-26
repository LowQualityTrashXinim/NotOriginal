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
	/// <summary>Regal Crown, made from the Jeweler's Crown.</summary>
	public class RegalCrown : JewelersCrown
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;
		protected override int Defense => 3;

		protected override float Damage => 0.04f;
		protected override int Crit => 4;
		protected override int Vigor => 25;
		protected virtual int Gems => 1;
		static readonly int[] Bolts = { ProjectileID.AmethystBolt, ProjectileID.TopazBolt, ProjectileID.SapphireBolt, ProjectileID.EmeraldBolt, ProjectileID.RubyBolt, ProjectileID.DiamondBolt, ProjectileID.AmberBolt };
		int time;

		protected override void Update(Player p) {
			base.Update(p);
			if (++time < 240 || !Mine(p)) return;
			List<NPC> near = Near(p.Center, 35f);
			if (near.Count == 0) return;
			time = 0;
			for (int i = 0; i < Gems; i++) {
				NPC target = near[i % near.Count];
				float off = (i / near.Count) * 0.15f * (i % 2 == 0 ? 1 : -1);
				Fire(p, Main.rand.Next(Bolts), p.Top, (target.Center - p.Top).SafeNormalize(Vector2.UnitX).RotatedBy(off) * 12f, Pct(Weapon(p), 0.8f, 20));
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<JewelersCrown>().AddIngredient(ItemID.HellstoneBar, 10).AddIngredient(ItemID.LargeAmethyst).AddTile(TileID.TinkerersWorkbench).Register();
			CreateRecipe().AddIngredient<JewelersCrown>().AddIngredient(ItemID.HellstoneBar, 15).AddIngredient(ItemID.Bone, 20).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
