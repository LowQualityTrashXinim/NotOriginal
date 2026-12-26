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
	/// <summary>+10 barrier: it soaks damage before your life and refills after 5s without being hit.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class TungstenBulwark : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 3;

		protected virtual int Barrier => 10;

		protected override void Update(Player p) => p.GetModPlayer<AegisPlayer>().barrierMax += Barrier;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TungstenBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
