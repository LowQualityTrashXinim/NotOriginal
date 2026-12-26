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
	/// <summary>A hit for 20% of your maximum life or more deals 40% less.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class GildedScutum : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 4;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (p.HasBuff<ScutumCooldown>()) return;
			m.ModifyHurtInfo += (ref Player.HurtInfo info) => {
				if (info.Damage < p.statLifeMax2 / 5) return;
				info.Damage = info.Damage * 6 / 10;
				p.AddBuff(ModContent.BuffType<ScutumCooldown>(), 1800);
			};
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
