using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class ChainCodex : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(52, 12, 22, ModContent.ProjectileType<ChainBolt>(), 12f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item93);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(12).AddIngredient(ItemID.SpellTome).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.Bookcases).Register();
		}
	}
}
