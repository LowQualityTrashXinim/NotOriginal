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
	/// <summary>Use: fires 14 ink bolts in every direction, dealing 26 damage each, inflicting 3 Hex.</summary>
	public class CursedInkwell : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Ring(p, Kit.Power(p, 3, 0.5f, W5Style.Ink, Affliction.Hex, 3), 14);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.15f);
			Kit.Give(p, Stat.Stacks, 2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.DarkShard).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
