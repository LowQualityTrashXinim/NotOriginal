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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>+3% critical strike chance.</summary>
	public class PlatinumCufflinks : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected override void Update(Player p) => p.GetCritChance(DamageClass.Generic) += 3;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (target.life >= target.lifeMax) m.SourceDamage += 0.2f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.Silk, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
