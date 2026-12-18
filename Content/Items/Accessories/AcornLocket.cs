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
	public class AcornLocket : W7Accessory
	{
		protected override int Rarity => ItemRarityID.White;
		protected override int Value => Item.sellPrice(silver: 30);

		protected override void Apply(Player player, Wave7AccessoryPlayer a) => a.acornLocket = true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(6).AddIngredient(ItemID.Acorn, 5).AddTile(TileID.WorkBenches).Register();
		}
	}
}
