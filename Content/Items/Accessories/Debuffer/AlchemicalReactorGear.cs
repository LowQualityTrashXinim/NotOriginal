using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Every 3s, bursts up to 5 enemies that have both Burn and Frost, dealing 125 damage within 8 tiles of each.</summary>
	public class AlchemicalReactorGear : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Burn, Affliction.Frost, Kit.Power(p, 4, 1.4f, W5Style.Water), 8f));
			Kit.Every(p, this, 1, 3f, () => Kit.React(p, Affliction.Toxin, Affliction.Bleed, Kit.Power(p, 4, 1.4f, W5Style.Spore), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
