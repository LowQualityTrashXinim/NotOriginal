using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Elements;

namespace NotOriginal.Content.Items.Artifacts
{
	/// <summary>Levels artifacts. Comes from breaking them.</summary>
	public class GildedDust : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 100;

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 18;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 1);
		}
	}

	/// <summary>Dropped by every boss. Holds 2 artifacts from the sets the world has reached.</summary>
	public class ArtifactCache : ModItem
	{
		public override void SetStaticDefaults() => Item.ResearchUnlockCount = 3;

		public override void SetDefaults() {
			Item.width = 30;
			Item.height = 24;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override bool CanRightClick() => true;

		public override void RightClick(Player player) {
			for (int i = 0; i < 2; i++) player.QuickSpawnItem(player.GetSource_OpenItem(Type), Random());
			player.QuickSpawnItem(player.GetSource_OpenItem(Type), ModContent.ItemType<GildedDust>(), Main.rand.Next(4, 9));
		}

		static int Stage => NPC.downedAncientCultist ? 4 : NPC.downedPlantBoss ? 3 : Main.hardMode ? 2 : NPC.downedBoss2 ? 1 : 0;

		/// <summary>Sets of the newest stage are three times as likely.</summary>
		static int Random() {
			List<int> pool = new();
			foreach (Artifact a in ModContent.GetContent<Artifact>()) {
				if (a.Set.Stage > Stage) continue;
				for (int i = a.Set.Stage == Stage ? 3 : 1; i > 0; i--) pool.Add(a.Type);
			}
			return Main.rand.Next(pool);
		}
	}

	public class ArtifactDrops : GlobalNPC
	{
		public override void ModifyGlobalLoot(GlobalLoot globalLoot) =>
			globalLoot.Add(ItemDropRule.ByCondition(new Conditions.LegacyHack_IsABoss(), ModContent.ItemType<ArtifactCache>()));
	}
}
