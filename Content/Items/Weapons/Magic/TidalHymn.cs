using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class TidalHymn : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 30;
			Item.damage = 40;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 10;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item85;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<HymnBubble>();
			Item.shootSpeed = 6f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddIngredient(ItemID.WaterBolt).AddTile(TileID.Bookcases).Register();
		}
	}
}
