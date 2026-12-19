using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>A progression line's key or core: a boss drop that points to the next step of its line.</summary>
	public abstract class LineItem : ModItem
	{
		protected virtual int Rarity => ItemRarityID.Orange;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(gold: 1);
		}
	}
}
