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
	/// <summary>Enemies that touch you are weighed down for 2s: non-boss enemies move 40% slower.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class LeadPavise : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 4;

		protected override void Update(Player p) => p.moveSpeed -= 0.05f;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Attacker(info.DamageSource) is NPC n) Marks(n).weighed = 120;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LeadBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
