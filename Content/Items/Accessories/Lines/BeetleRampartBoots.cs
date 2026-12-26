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
	/// <summary>Beetle Rampart Boots, made from the Adamant Rampart Boots: everything it does, stronger, and more.</summary>
	public class BeetleRampartBoots : AdamantRampartBoots
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 12f); Kit.Give(p, Stat.Thorns, 0.25f); }
			p.noKnockback = true;
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 2.5f, () => Kit.Nova(p, Kit.Thorn(p, 4, 0.7f, W5Style.Steel), 10f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<AdamantRampartBoots>().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
