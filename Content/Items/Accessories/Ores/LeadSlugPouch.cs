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
	/// <summary>Ranged hits have a 1 in 6 chance to deal +50% damage with x1.5 knockback.</summary>
	public class LeadSlugPouch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (!Is(m.DamageType, DamageClass.Ranged) || !Main.rand.NextBool(6)) return;
			m.SourceDamage += 0.5f;
			m.Knockback *= 1.5f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LeadBar, 8).AddIngredient(ItemID.Leather, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
