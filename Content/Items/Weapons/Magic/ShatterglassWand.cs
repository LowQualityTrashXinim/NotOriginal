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
	public class ShatterglassWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 34;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 9;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item28;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<IceCrystalBolt>();
			Item.shootSpeed = 13f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
