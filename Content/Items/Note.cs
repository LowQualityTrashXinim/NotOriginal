using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items
{
    public class Note : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 41;
            Item.height = 29;
            Item.value = 0;
            Item.rare = ItemRarityID.Gray;
        }

        public override void AddRecipes()
        {
            CreateRecipe().AddIngredient(ItemID.DirtBlock, 99999).Register();
        }
    }
}
