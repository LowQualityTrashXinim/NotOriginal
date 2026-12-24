using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Roguelike;

namespace NotOriginal.Content.NPCs.Roguelike
{
	/// <summary>
	/// The shopkeeper of a roguelike run. Stands in the shop room and sells the depth's random stock
	/// (<see cref="RunSystem.Shop"/>); each item can be bought once. Can't be hurt and never leaves.
	/// </summary>
	public class WanderingPeddler : ModNPC
	{
		public const string ShopName = "Shop";

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.ActsLikeTownNPC[Type] = true;
			NPCID.Sets.NoTownNPCHappiness[Type] = true;
			NPCID.Sets.NPCBestiaryDrawModifiers hide = new NPCID.Sets.NPCBestiaryDrawModifiers() { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, hide);
		}

		public override void SetDefaults() {
			NPC.width = 20;
			NPC.height = 42;
			NPC.aiStyle = -1;
			NPC.friendly = true;
			NPC.dontTakeDamage = true;
			NPC.immortal = true;
			NPC.lifeMax = 250;
			NPC.knockBackResist = 0f;
			NPC.npcSlots = 0f;
		}

		public override bool CheckActive() => false;
		public override bool CanChat() => true;
		public override bool NeedSaving() => false;

		public override void AI() {
			NPC.velocity.X = 0f;
			Player p = Main.player[Player.FindClosest(NPC.position, NPC.width, NPC.height)];
			NPC.direction = NPC.spriteDirection = p.Center.X > NPC.Center.X ? 1 : -1;
			Lighting.AddLight(NPC.Center, 0.5f, 0.4f, 0.25f);
		}

		public override string GetChat() => Language.GetTextValue("Mods.NotOriginal.Roguelike.Peddler.Chat" + Main.rand.Next(1, 5));

		public override void SetChatButtons(ref string button, ref string button2) {
			button = Language.GetTextValue("LegacyInterface.28");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName) {
			if (firstButton) shopName = ShopName;
		}

		public override void AddShops() {
			new NPCShop(Type, ShopName).Register();
		}

		public override void ModifyActiveShop(string shopName, Item[] items) {
			for (int i = 0; i < items.Length; i++) items[i] = new Item();
			int slot = 0;
			foreach (ShopEntry e in RunSystem.Shop) {
				if (slot >= items.Length) break;
				Item item = new Item(e.Type);
				item.shopCustomPrice = e.Price;
				item.buyOnce = e.Once;
				items[slot++] = item;
			}
		}
	}
}
