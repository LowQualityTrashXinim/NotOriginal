using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	public class EchoCrystal : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.ItemNoGravity[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Pink;
			Item.material = true;
		}

		public override void PostUpdate() {
			Lighting.AddLight(Item.Center, new Vector3(0.35f, 0.3f, 0.55f));
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f);

		public override void AddRecipes() {
			CreateRecipe(3)
				.AddIngredient(ItemID.HallowedBar, 2)
				.AddIngredient(ItemID.CrystalShard)
				.AddIngredient(ItemID.SoulofLight)
				.AddIngredient(ItemID.SoulofNight)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
