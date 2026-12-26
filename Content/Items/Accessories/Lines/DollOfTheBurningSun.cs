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
	/// <summary>Doll of the Burning Sun, made from the Pyre Doll: everything it does, stronger, and more.</summary>
	public class DollOfTheBurningSun : PyreDoll
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Nova(p, Kit.Power(p, 5, 0.8f, W5Style.Fire, Affliction.Burn, 3), 14f));
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Blast(p, target, Kit.Power(p, 5, 0.7f, W5Style.Fire), 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PyreDoll>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
