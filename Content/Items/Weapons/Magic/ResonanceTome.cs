using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class ResonanceTome : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 30;
			Item.damage = 48;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 8;
			Item.useTime = 18;
			Item.useAnimation = 18;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item43;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ResonantBolt>();
			Item.shootSpeed = 10f;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<EchoCrystal>(12)
				.AddIngredient(ItemID.SpellTome)
				.AddTile(TileID.Bookcases)
				.Register();
		}
	}
}
