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
	/// <summary>Use: sends a lightning beam through up to 15 enemies, dealing 204 damage each, inflicting 3 Shock and drops 8 lightning beams from the sky on random enemies, dealing 170 damage each.</summary>
	public class HeartOfTheStormJar : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Chain(p, Kit.Power(p, 5, 1.2f, W5Style.Electric, Affliction.Shock, 3), 15) | Kit.Skyfall(p, Kit.Power(p, 5, 1f, W5Style.Electric), 8);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.2f);
			Kit.Give(p, Stat.Tempo, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentVortex, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
