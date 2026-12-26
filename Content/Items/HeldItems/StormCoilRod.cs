using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: sends a lightning beam through up to 12 enemies, dealing 62 damage each, inflicting 5 Shock.</summary>
	public class StormCoilRod : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Cooldown => 11;

		protected override bool Use(Player p) {
			return Kit.Chain(p, Kit.Power(p, 4, 0.7f, W5Style.Electric, Affliction.Shock, 5), 12);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.6f, () => Kit.Miasma(p, 14f, Affliction.Shock, 2, 4));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
