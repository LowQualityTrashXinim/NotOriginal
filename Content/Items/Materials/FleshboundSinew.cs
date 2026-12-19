using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Dropped by the Wall of Flesh. Crafts the weapons that come after that boss.</summary>
	public class FleshboundSinew : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.LightRed;
			Item.material = true;
		}
	}
}
