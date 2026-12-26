using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Blocks a hit completely and sends a lightning beam through up to 8 enemies, dealing (136 + 240% of your defense) damage each, inflicting 3 Shock and removes one debuff from you (CD: 12s, shared by everything that blocks).</summary>
	public class LunaticsMirror : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 12f)) { Kit.Chain(p, Kit.Thorn(p, 5, 1.6f, W5Style.Electric, Affliction.Shock, 3), 8); Kit.Cleanse(p); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
