using SubworldLibrary;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Dimensions;
using NotOriginal.Common.Roguelike;

namespace NotOriginal.Content.Items.Dimensions
{
	/// <summary>Opens the Mirage Hall. Not used up, and made without anything that has to drop.</summary>
	public class MirageDoorknob : ModItem
	{
		static uint lastHint;

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.useAnimation = Item.useTime = 45;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.rare = ItemRarityID.Green;
			Item.value = Item.sellPrice(silver: 50);
		}

		static string Refusal(Player player) =>
			RunSystem.Active || SubworldSystem.AnyActive() ? "NotHere"
			: Main.netMode != NetmodeID.SinglePlayer ? "SinglePlayer"
			: !NPC.downedBoss2 ? "TooEarly"
			: !player.ZoneDesert && !player.ZoneUndergroundDesert ? "NeedDesert"
			: Main.CurrentFrameFlags.AnyActiveBossNPC ? "BossNear"
			: null;

		public override bool CanUseItem(Player player) {
			string why = Refusal(player);
			if (why == null) return true;
			if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - lastHint > 90) {
				lastHint = Main.GameUpdateCount;
				Main.NewText(Language.GetTextValue("Mods.NotOriginal.MirageHall." + why), 200, 200, 160);
			}
			return false;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer || !player.ItemAnimationJustStarted) return true;
			SoundEngine.PlaySound(SoundID.DoorOpen, player.Center);
			DimensionPlayer.Remember(player);
			SubworldSystem.Enter<MirageHall>();
			return true;
		}

		public override void AddRecipes() {
			foreach (int bar in new[] { ItemID.GoldBar, ItemID.PlatinumBar }) {
				CreateRecipe().AddIngredient(bar, 5).AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Glass, 10).AddTile(TileID.Anvils).Register();
			}
		}
	}
}
