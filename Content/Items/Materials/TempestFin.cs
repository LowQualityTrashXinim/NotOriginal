using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Dropped by Duke Fishron. Crafts the weapons that come after that boss.</summary>
	public class TempestFin : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Yellow;
			Item.material = true;
		}
	}
}
