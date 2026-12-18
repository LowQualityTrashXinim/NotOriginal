using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	/// <summary>Wave 5 accessories. Effects live in <see cref="Wave5Player"/>.</summary>
	public abstract class W5Accessory : ModAccessory
	{
		protected abstract void Set(Wave5Player w5);

		protected override void Apply(AccessoryPlayer acc, Player player) => Set(player.GetModPlayer<Wave5Player>());
	}
}
