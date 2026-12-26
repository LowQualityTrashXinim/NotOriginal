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
	/// <summary>Use: inflicts 5 Frost on every enemy within 18 tiles and leaves a field of 16 tiles for 4s that slows enemies and their projectiles.</summary>
	public class FrozenMetronome : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 18f, Affliction.Frost, 5, 3) | Kit.Stasis(p, 16f, 4f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Lasting, 0.3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.SoulofNight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
