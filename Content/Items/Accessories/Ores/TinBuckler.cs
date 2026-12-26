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
	/// <summary>+4% movement speed.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class TinBuckler : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 2;

		protected override void Update(Player p) => p.moveSpeed += 0.04f;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (FromShot(m.DamageSource)) m.FinalDamage *= 0.9f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TinBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
