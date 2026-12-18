using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	public abstract class ModAccessory : ModItem
	{
		protected abstract int Rarity { get; }
		protected abstract int Value { get; }
		protected abstract void Apply(AccessoryPlayer acc, Player player);

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Value;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			Apply(player.GetModPlayer<AccessoryPlayer>(), player);
		}
	}
}
