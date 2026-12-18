using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Accessories
{
	public class GoldTooth : W7Accessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Value => Item.sellPrice(gold: 1);

		protected override void Apply(Player player, Wave7AccessoryPlayer a) => a.goldTooth = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 6).AddIngredient(ItemID.Chain, 2).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 6).AddIngredient(ItemID.Chain, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
