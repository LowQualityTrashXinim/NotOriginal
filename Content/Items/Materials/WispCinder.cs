using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Summon material for Lanternkeeper: dropped by creatures of its area and found in its abandoned structure.</summary>
	public class WispCinder : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 4);
			Item.rare = ItemRarityID.Blue;
			Item.material = true;
		}
	}
}
