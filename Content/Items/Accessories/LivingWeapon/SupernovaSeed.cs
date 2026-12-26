using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 3s, releases a fire blast around you, dealing 237 damage within 18 tiles, inflicting 3 Burn.</summary>
	public class SupernovaSeed : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Nova(p, Kit.Power(p, 5, 1.4f, W5Style.Fire, Affliction.Burn, 3), 18f));
		}

		public override void OnSlay(Player p, NPC target) {
			if (Kit.Nth(p, this, 1, 8)) Kit.Nova(p, Kit.Power(p, 5, 2.5f, W5Style.Fire), 26f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
