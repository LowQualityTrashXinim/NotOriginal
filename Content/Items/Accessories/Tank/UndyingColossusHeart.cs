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
	/// <summary>Killing an enemy heals 20 life over 4s.</summary>
	public class UndyingColossusHeart : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 80f);
			Kit.Give(p, Stat.Regen, 3f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Mend(p, 20f, 4f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 5, 1.6f, W5Style.Petal), 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
