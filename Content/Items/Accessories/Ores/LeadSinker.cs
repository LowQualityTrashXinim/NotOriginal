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
	/// <summary>Hitting an enemy has a 1 in 5 chance to weigh it down for 2s: non-boss enemies move 40% slower.</summary>
	public class LeadSinker : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual float WeighChance => 0.2f;
		protected virtual float WeighedBonus => 0f;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Marks(target).weighed > 0) m.SourceDamage += WeighedBonus;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Roll(WeighChance)) Marks(target).weighed = 120;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Cobweb, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
