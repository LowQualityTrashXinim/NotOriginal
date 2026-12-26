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
	/// <summary>Killing an enemy heals 3 life.</summary>
	public class VampireHuntersMedallion : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
			Kit.Give(p, Stat.Tempo, 0.15f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Heal(p, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
