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
	public class PenumbralShroud : W7Accessory
	{
		protected override int Rarity => ItemRarityID.Cyan;
		protected override int Value => Item.sellPrice(gold: 8);

		protected override void Apply(Player player, Wave7AccessoryPlayer a) => a.penumbralShroud = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(8).AddTile(TileID.Loom).Register();
		}
	}
}
