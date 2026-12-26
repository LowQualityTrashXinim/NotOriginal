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
	/// <summary>Use: summons 5 moon spirits that hunt for 6s, dealing 36 damage, inflicting 2 Hex.</summary>
	public class SeanceTableLantern : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 4, 0.4f, W5Style.Lunar, Affliction.Hex, 2), 5, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Potency, 0.03f * Math.Min(8, Kit.Afflicted(p, 40f)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
