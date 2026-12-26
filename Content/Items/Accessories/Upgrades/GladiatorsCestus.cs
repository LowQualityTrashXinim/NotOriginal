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
	/// <summary>Gladiator's Cestus, made from the Brawler's Cestus.</summary>
	public class GladiatorsCestus : BrawlersCestus
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override float MeleeBonus => 0.1f;
		protected override float Punch => 0.75f;

		protected override void Update(Player p) {
			base.Update(p);
			p.GetAttackSpeed(DamageClass.Melee) += 0.12f;
			p.autoReuseGlove = true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BrawlersCestus>().AddIngredient(ItemID.FeralClaws).AddIngredient(ItemID.SoulofNight, 8).AddRecipeGroup("NotOriginal:AdamantiteBar", 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
