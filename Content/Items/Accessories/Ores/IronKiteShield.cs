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
	/// <summary>While standing still for 1s: +4 defense.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class IronKiteShield : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 3;

		protected virtual int Braced => 4;
		/// <summary>Seconds the stance lasts after you move.</summary>
		protected virtual int Linger => 0;
		int stillFor, lingerFor;
		protected bool InStance => stillFor >= 60 || lingerFor > 0;

		protected override void Update(Player p) {
			if (Still(p)) stillFor++;
			else {
				if (stillFor >= 60) lingerFor = Linger * 60;
				stillFor = 0;
				if (lingerFor > 0) lingerFor--;
			}
			if (InStance) Stance(p);
		}

		protected virtual void Stance(Player p) => p.statDefense += Braced;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IronBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
