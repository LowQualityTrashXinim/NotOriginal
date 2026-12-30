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
	/// <summary>Opens a boss's dimension. Not used up, and made without anything that has to drop by chance.</summary>
	public abstract class DimensionKey : ModItem
	{
		static uint lastHint;

		/// <summary>Class name of its dimension, for the texts.</summary>
		protected abstract string To { get; }
		protected abstract void Open();
		/// <summary>The boss before it is beaten.</summary>
		protected abstract bool InTime { get; }
		protected virtual bool InPlace(Player player) => true;
		protected virtual SoundStyle Sound => SoundID.DoorOpen;
		protected abstract int Rarity { get; }

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.useAnimation = Item.useTime = 45;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(silver: 50);
		}

		string Refusal(Player player) =>
			RunSystem.Active || SubworldSystem.AnyActive() ? "NotHere"
			: Main.netMode != NetmodeID.SinglePlayer ? "SinglePlayer"
			: !InTime ? To + ".TooEarly"
			: !InPlace(player) ? To + ".WrongPlace"
			: Main.CurrentFrameFlags.AnyActiveBossNPC ? "BossNear"
			: null;

		public override bool CanUseItem(Player player) {
			string why = Refusal(player);
			if (why == null) return true;
			if (player.whoAmI == Main.myPlayer && Main.GameUpdateCount - lastHint > 90) {
				lastHint = Main.GameUpdateCount;
				Main.NewText(Language.GetTextValue("Mods.NotOriginal.Dimensions." + why), 200, 200, 160);
			}
			return false;
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer || !player.ItemAnimationJustStarted) return true;
			SoundEngine.PlaySound(Sound, player.Center);
			DimensionPlayer.Remember(player);
			Open();
			return true;
		}
	}
}
