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
	/// <summary>Pipe of Solar Ash, made from the Pipe of the Pumpkin Moon: everything it does, stronger, and more.</summary>
	public class PipeOfSolarAsh : PipeOfThePumpkinMoon
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.3f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Miasma(p, 18f, Affliction.Burn, 4, 5));
			Kit.Every(p, this, 1, 4f, () => Kit.React(p, Affliction.Burn, Affliction.Toxin, Kit.Power(p, 5, 1.2f, W5Style.Fire), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PipeOfThePumpkinMoon>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
