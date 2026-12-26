using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Rampart Boots of the Immovable, made from the Beetle Rampart Boots: everything it does, stronger, and more.</summary>
	public class RampartBootsOfTheImmovable : BeetleRampartBoots
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 18f); Kit.Give(p, Stat.Thorns, 0.4f); }
			p.noKnockback = true;
			if (Kit.Still(p)) Kit.Give(p, Stat.Regen, 6f);
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 1.5f, () => Kit.Nova(p, Kit.Thorn(p, 5, 0.7f, W5Style.Steel), 14f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BeetleRampartBoots>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
