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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>Take 8% less damage from projectiles.</summary>
	public class AmethystPendant : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 1;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (FromShot(m.DamageSource)) m.FinalDamage *= p.statLife < p.statLifeMax2 / 2 ? 0.84f : 0.92f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 6).AddIngredient(ItemID.Chain).AddTile(TileID.Anvils).Register();
		}
	}
}
