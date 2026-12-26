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
	/// <summary>Use: inflicts 5 Hex and 4 Rot on every enemy within 20 tiles.</summary>
	public class NecronomiconPage : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Cooldown => 13;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 20f, Affliction.Hex, 5, 4) | Kit.Miasma(p, 20f, Affliction.Rot, 4, 4);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 14f, 0.6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
