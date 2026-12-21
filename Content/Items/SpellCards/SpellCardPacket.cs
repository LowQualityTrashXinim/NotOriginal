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
			Common.Players.SpellGearPlayer g = player.GetModPlayer<Common.Players.SpellGearPlayer>();
			int count = g.On(Gear.Gear.ArchivistsBinder) ? 4 : 3;
			// Fortune's Ledger: 1 in 4 packets swap one card for a Legendary.
			int legendary = g.On(Gear.Gear.FortunesLedger) && Main.rand.NextBool(4) ? Main.rand.Next(count) : -1;
			for (int i = 0; i < count; i++) {
				CardDef card = SpellCardLoader.Random(Main.rand);
				if (i == legendary) {
					var pool = SpellCardLoader.Cards.FindAll(c => c.Rarity == 3);
					card = pool[Main.rand.Next(pool.Count)];
				}
				player.QuickSpawnItem(player.GetSource_OpenItem(Type), card.ItemType);
			}
		}
	}
}
