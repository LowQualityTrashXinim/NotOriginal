using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Summon material for Rimeheart: dropped by creatures of its area and found in its abandoned structure.</summary>
	public class RimeSplinter : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 18;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(silver: 10);
			Item.rare = ItemRarityID.Pink;
			Item.material = true;
		}
	}
}
