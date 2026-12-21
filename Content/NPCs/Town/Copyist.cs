using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Content.NPCs.Town
{
	/// <summary>
	/// The Copyist: a resident who copies the spells it remembers onto cards. Moves in once any player carries a spell
	/// card or packet, or once any boss is down. Sells packets, plus 6 cards that change every day.
	/// </summary>
	[AutoloadHead]
	public class Copyist : ModNPC
	{
		const string Shop = "Shop";

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 25;
			NPCID.Sets.ExtraFramesCount[Type] = 9;
			NPCID.Sets.AttackFrameCount[Type] = 4;
			NPCID.Sets.DangerDetectRange[Type] = 600;
			NPCID.Sets.AttackType[Type] = 0;
			NPCID.Sets.AttackTime[Type] = 60;
			NPCID.Sets.AttackAverageChance[Type] = 30;
			NPCID.Sets.HatOffsetY[Type] = 4;
			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers { Velocity = 1f };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
		}

		public override void SetDefaults() {
			NPC.townNPC = true;
			NPC.friendly = true;
			NPC.width = 18;
			NPC.height = 40;
			NPC.aiStyle = NPCAIStyleID.Passive;
			NPC.damage = 10;
			NPC.defense = 15;
			NPC.lifeMax = 250;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			AnimationType = NPCID.Guide;
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Copyist"),
			});
		}

		public override bool CanTownNPCSpawn(int numTownNPCs) {
			if (NPC.downedSlimeKing || NPC.downedBoss1 || NPC.downedBoss2 || NPC.downedBoss3 || NPC.downedQueenBee || Main.hardMode) {
				return true;
			}
			int packet = ModContent.ItemType<SpellCardPacket>();
			foreach (Player p in Main.ActivePlayers) {
				foreach (Item item in p.inventory) {
					if (item.type == packet || item.ModItem is SpellCard) {
						return true;
					}
				}
			}
			return false;
		}

		public override List<string> SetNPCNameList() => new List<string> { "Ditto", "Echo", "Mimeo", "Tracer", "Replica", "Facsimile", "Carbon", "Iterant" };

		public override string GetChat() {
			WeightedRandom<string> chat = new WeightedRandom<string>();
			for (int i = 1; i <= 6; i++) {
				chat.Add(Language.GetTextValue("Mods.NotOriginal.NPCs.Copyist.Chat" + i));
			}
			return chat;
		}

		public override void SetChatButtons(ref string button, ref string button2) {
			button = Language.GetTextValue("LegacyInterface.28");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName) {
			if (firstButton) {
				shopName = Shop;
			}
		}

		public override void AddShops() {
			new NPCShop(Type, Shop)
				.Add(new Item(ModContent.ItemType<SpellCardPacket>()) { shopCustomPrice = Item.buyPrice(gold: 1) })
				.Register();
		}

		/// <summary>6 cards picked for the current day (the same all day, different tomorrow).</summary>
		public override void ModifyActiveShop(string shopName, Item[] items) {
			UnifiedRandom rand = new UnifiedRandom(Main.worldID * 31 + SpellCardWorld.Day);
			HashSet<int> picked = new HashSet<int>();
			int slot = 0;
			for (int tries = 0; tries < 60 && picked.Count < 6; tries++) {
				CardDef card = SpellCardLoader.Random(rand);
				if (!picked.Add(card.ItemType)) {
					continue;
				}
				while (slot < items.Length && items[slot] != null && !items[slot].IsAir) {
					slot++;
				}
				if (slot >= items.Length) {
					break;
				}
				Item item = new Item(card.ItemType);
				item.shopCustomPrice = Item.buyPrice(gold: 1 + 2 * card.Rarity * card.Rarity);
				items[slot] = item;
			}
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback) {
			damage = 20;
			knockback = 3f;
		}

		public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown) {
			cooldown = 30;
			randExtraCooldown = 30;
		}

		public override void TownNPCAttackProj(ref int projType, ref int attackDelay) {
			projType = ProjectileID.Shuriken;
			attackDelay = 1;
		}

		public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset) {
			multiplier = 11f;
			randomOffset = 1f;
		}
	}
}
