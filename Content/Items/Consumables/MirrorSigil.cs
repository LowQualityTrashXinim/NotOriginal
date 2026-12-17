using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Consumables
{
	/// <summary>Consumed by the Altar of Reflection to summon Mimesis. It does nothing on its own.</summary>
	public class MirrorSigil : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 20;
			Item.value = Item.sellPrice(gold: 2);
			Item.rare = ItemRarityID.Red;
		}

		public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) {
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.BossSpawners;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.LunarBar)
				.AddIngredient(ItemID.FragmentSolar, 2)
				.AddIngredient(ItemID.FragmentVortex, 2)
				.AddIngredient(ItemID.FragmentNebula, 2)
				.AddIngredient(ItemID.FragmentStardust, 2)
				.AddIngredient<EchoCrystal>(3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
