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
	/// <summary>Use: inflicts 4 Bleed on every enemy within 16 tiles and heals 60 life over 5s.</summary>
	public class LeechKingsGoblet : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 16f, Affliction.Bleed, 4, 3) | Kit.Mend(p, 60f, 5f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Feed(p, 28f, 6));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.SpiderFang, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
