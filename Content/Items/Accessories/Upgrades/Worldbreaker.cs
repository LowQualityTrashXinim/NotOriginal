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
	/// <summary>Worldbreaker, made from the Colossus Cestus.</summary>
	public class Worldbreaker : ColossusCestus
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override float MeleeBonus => 0.15f;
		protected override int Every => 4;
		protected override float Punch => 1.2f;
		int triumph;

		protected override void Update(Player p) {
			base.Update(p);
			if (triumph <= 0) return;
			triumph--;
			p.endurance += 0.12f;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Is(hit.DamageType, DamageClass.Melee)) triumph = 180;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ColossusCestus>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
