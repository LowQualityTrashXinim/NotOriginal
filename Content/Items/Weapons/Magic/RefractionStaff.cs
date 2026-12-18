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
	public class RefractionStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(38, 10, 20, ModContent.ProjectileType<RefractionBeam>(), 8f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item72);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}
}
