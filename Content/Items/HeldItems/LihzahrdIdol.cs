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
	/// <summary>Use: bursts into 12 fire rays 24 tiles long, dealing (90 + 300% of your defense) damage each, inflicting 3 Burn.</summary>
	public class LihzahrdIdol : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Star(p, Kit.Thorn(p, 4, 2f, W5Style.Fire, Affliction.Burn, 3), 12, 24f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Star(p, Kit.Thorn(p, 4, 0.7f, W5Style.Fire), 4, 12f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
