using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Consumables
{
	/// <summary>Base for consumable boss summons that only work in a specific place.</summary>
	public abstract class BossSummonItem : ModItem
	{
		protected abstract int BossType { get; }
		protected abstract bool ValidSpot(Player player);
		private static uint lastHintTick;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
			this.GetLocalization("WrongPlace"); // registers the key so it shows up in the localization file
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 20;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.consumable = true;
		}

		public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) {
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.BossSpawners;
		}

		public override bool CanUseItem(Player player) {
			if (NPC.AnyNPCs(BossType)) {
				return false;
			}
			if (!ValidSpot(player)) {
				if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - lastHintTick > 120) {
					lastHintTick = Main.GameUpdateCount;
					Main.NewText(this.GetLocalization("WrongPlace").Value, 200, 200, 160);
				}
				return false;
			}
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				SoundEngine.PlaySound(SoundID.Roar, player.position);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					NPC.SpawnOnPlayer(player.whoAmI, BossType);
				}
				else {
					NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: BossType);
				}
			}
			return true;
		}
	}

	public class LuminousSporeBulb : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Gloomcap.GloomcapSovereign>();
		protected override bool ValidSpot(Player player) => player.ZoneGlowshroom;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 10);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.GlowingMushroom, 15)
				.AddIngredient(ItemID.Lens, 2)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}

	public class SirenConch : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Cantor.CantorOfTheDeep>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneBeach;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Coral, 5)
				.AddIngredient(ItemID.Seashell, 3)
				.AddIngredient(ItemID.SoulofLight, 4)
				.AddIngredient(ItemID.SoulofNight, 4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class ForbiddenIndex : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Archivist.Archivist>();
		protected override bool ValidSpot(Player player) => NPC.downedPlantBoss && player.ZoneDungeon;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 3);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Book, 3)
				.AddIngredient(ItemID.Ectoplasm, 6)
				.AddIngredient<Materials.EchoCrystal>(5)
				.AddTile(TileID.Bookcases)
				.Register();
		}
	}

	public class TarnishedClapper : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Cinderbell.Cinderbell>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss3 && player.ZoneUnderworldHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(silver: 50);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.HellstoneBar, 6)
				.AddIngredient(ItemID.Bone, 20)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class FrigidLocket : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Rimeheart.Rimeheart>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneSnow;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.IceBlock, 30)
				.AddIngredient(ItemID.HallowedBar, 5)
				.AddIngredient(ItemID.SoulofLight, 3)
				.AddIngredient(ItemID.SoulofNight, 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsBeacon : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Herald.StarfallHerald>();
		protected override bool ValidSpot(Player player) => NPC.downedGolemBoss && player.ZoneSkyHeight;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Yellow;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.FallenStar, 15)
				.AddIngredient<Materials.EchoCrystal>(10)
				.AddIngredient(ItemID.BeetleHusk, 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ShimmeringScarab : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Matriarch.MirageMatriarch>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss2 && player.ZoneDesert;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 30);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.AntlionMandible, 3)
				.AddIngredient(ItemID.SandBlock, 25)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class PrismaticLens : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Refractor.Refractor>();
		protected override bool ValidSpot(Player player) => Main.hardMode && player.ZoneHallow;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 1);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.CrystalShard, 10)
				.AddIngredient(ItemID.PixieDust, 10)
				.AddIngredient(ItemID.SoulofLight, 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class BlankPage : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Original.TheOriginal>();
		protected override bool ValidSpot(Player player) => Common.Systems.DownedBossSystem.downedMimesis && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Purple;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<Materials.MirrorEssence>(10)
				.AddIngredient<Materials.Heartwood>()
				.AddIngredient<Materials.GlowcapFiber>()
				.AddIngredient<Materials.MirageSilk>()
				.AddIngredient<Materials.EmberBronze>()
				.AddIngredient<Materials.SirenScale>()
				.AddIngredient<Materials.PrismShard>()
				.AddIngredient<Materials.RimeShard>()
				.AddIngredient<Materials.ArchiveFragment>()
				.AddIngredient<Materials.StarlitPlume>()
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
