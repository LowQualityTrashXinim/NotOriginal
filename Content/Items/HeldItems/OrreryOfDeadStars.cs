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
	/// <summary>Use: drops 16 star beams from the sky on random enemies, dealing 170 damage each.</summary>
	public class OrreryOfDeadStars : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Skyfall(p, Kit.Power(p, 5, 1f, W5Style.Star), 16);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Reach, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 5, 0.7f, W5Style.Star), 6, 11f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
