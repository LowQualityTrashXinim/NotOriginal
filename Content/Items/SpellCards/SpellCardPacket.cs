using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.SpellCards
{
	/// <summary>Right-click to open: 3 random spell cards, weighted by rarity. Every boss drops one; enemies have a 1% chance.</summary>
	public class SpellCardPacket : ModItem
	{
		public override string Texture => "NotOriginal/Content/Items/SpellCards/Cards/SpellCardPacket";

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 10;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 28;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(silver: 50);
		}

		public override bool CanRightClick() => true;

		public override void RightClick(Player player) {
			for (int i = 0; i < 3; i++) {
				player.QuickSpawnItem(player.GetSource_OpenItem(Type), SpellCardLoader.Random(Main.rand).ItemType);
			}
		}
	}
}
