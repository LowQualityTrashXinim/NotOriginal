using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Summon material for Heartbloom: dropped by creatures of its area and found in its abandoned structure.</summary>
	public class WitheredPetal : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 15);
			Item.rare = ItemRarityID.Lime;
			Item.material = true;
		}
	}
}
