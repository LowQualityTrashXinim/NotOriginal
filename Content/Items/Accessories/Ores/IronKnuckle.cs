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
	/// <summary>+6% melee damage.</summary>
	public class IronKnuckle : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		protected virtual float MeleeBonus => 0.06f;

		protected override void Update(Player p) {
			p.GetDamage(DamageClass.Melee) += MeleeBonus;
			p.GetKnockback(DamageClass.Melee) += 0.2f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 8).AddIngredient(ItemID.Leather, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
