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
	/// <summary>Adamant Rampart Boots, made from the Hellforged Rampart Boots: everything it does, stronger, and more.</summary>
	public class AdamantRampartBoots : HellforgedRampartBoots
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			if (Kit.Still(p)) { Kit.Give(p, Stat.Defense, 8f); Kit.Give(p, Stat.Thorns, 0.2f); }
			p.noKnockback = true;
		}

		public override void Late(Player p) {
			if (Kit.Still(p)) Kit.Every(p, this, 0, 3f, () => Kit.Nova(p, Kit.Thorn(p, 3, 0.7f, W5Style.Steel), 8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HellforgedRampartBoots>().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<HellforgedRampartBoots>().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
