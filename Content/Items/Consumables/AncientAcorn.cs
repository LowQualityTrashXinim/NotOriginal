using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.NPCs.Rootwarden;

namespace NotOriginal.Content.Items.Consumables
{
	/// <summary>Summons the Rootwarden. Only works on the forest surface during the day.</summary>
	public class AncientAcorn : ModItem
	{
		public static LocalizedText WrongPlaceText { get; private set; }
		private static uint lastHintTick;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
			WrongPlaceText = this.GetLocalization("WrongPlace");
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 24;
			Item.maxStack = 20;
			Item.value = Item.sellPrice(silver: 2);
			Item.rare = ItemRarityID.Blue;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.consumable = true;
		}

		public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) {
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.BossSpawners;
		}

		public static bool ValidSpot(Player player) => Main.dayTime && player.ZoneForest && player.ZoneOverworldHeight;

		public override bool CanUseItem(Player player) {
			if (NPC.AnyNPCs(ModContent.NPCType<Rootwarden>())) {
				return false;
			}
			if (!ValidSpot(player)) {
				// CanUseItem runs every frame while the button is held, so only show the hint every 2 seconds.
				if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - lastHintTick > 120) {
					lastHintTick = Main.GameUpdateCount;
					Main.NewText(WrongPlaceText.Value, 120, 200, 90);
				}
				return false;
			}
			return true;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer) {
				SoundEngine.PlaySound(SoundID.Roar, player.position);
				int type = ModContent.NPCType<Rootwarden>();
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					NPC.SpawnOnPlayer(player.whoAmI, type);
				}
				else {
					NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: type);
				}
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient(ItemID.Acorn, 5)
				.AddRecipeGroup(RecipeGroupID.Wood, 20)
				.AddIngredient<Rootknot>(2)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
