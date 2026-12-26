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
	/// <summary>Killing an enemy heals 4 life.</summary>
	public class HungerIdol : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			Kit.Give(p, Stat.Regen, 0.5f * Math.Min(6, Kit.Near(p.Center, 25f).Count));
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Heal(p, 4);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
