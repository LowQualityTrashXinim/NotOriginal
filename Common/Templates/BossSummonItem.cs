using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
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
}
