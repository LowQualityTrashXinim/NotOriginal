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
	/// <summary>Dead Star, made from the Singularity Weight.</summary>
	public class DeadStar : SingularityWeight
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override float WeighChance => 1f;
		protected override float WeighedBonus => 0.16f;
		protected override int CrushEvery => 6;
		int fall;

		protected override void Update(Player p) {
			base.Update(p);
			if (fall > 0) fall--;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (fall > 0 || Marks(target).weighed <= 0) return;
			fall = 30;
			Pull(target.Center, 14f, 9f);
			Burst(p, target.Center, 8f, Pct(Weapon(p), 1.5f), W5Style.Void, 0f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SingularityWeight>().AddIngredient(ItemID.FragmentNebula, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
