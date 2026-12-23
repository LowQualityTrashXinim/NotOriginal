using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	/// <summary>The six build lines. Each has three tiers; only one item of a line can be worn.</summary>
	public enum BuildLine { Precision, Steady, Opener, Executioner, Bramble, Phantom }

	/// <summary>
	/// A build-defining accessory. It only reports its line and tier to <see cref="BuildPlayer"/>, which turns that into
	/// stats on <see cref="Global.PlayerStatsHandle"/> (crit damage, non-crit damage, first-strike, thorns...).
	/// Precision and Steady Hand can't be worn together (one wants crits, the other turns them off).
	/// </summary>
	public abstract class BuildAccessory : ModItem
	{
		public abstract BuildLine Line { get; }
		/// <summary>1 (pre-Hardmode), 2 (Hardmode), 3 (late Hardmode).</summary>
		public abstract int Tier { get; }
		protected virtual int Defense => 0;

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.defense = Defense;
			Item.rare = Tier switch { 1 => ItemRarityID.Green, 2 => ItemRarityID.Pink, _ => ItemRarityID.Yellow };
			Item.value = Item.sellPrice(gold: Tier switch { 1 => 1, 2 => 4, _ => 10 });
		}

		public override void UpdateAccessory(Player player, bool hideVisual) => player.GetModPlayer<BuildPlayer>().Offer(Line, Tier);

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) {
			if (equippedItem.ModItem is BuildAccessory a && incomingItem.ModItem is BuildAccessory b) {
				if (a.Line == b.Line) return false;
				bool clash = (a.Line == BuildLine.Precision && b.Line == BuildLine.Steady) || (a.Line == BuildLine.Steady && b.Line == BuildLine.Precision);
				if (clash) return false;
			}
			return true;
		}
	}
}
