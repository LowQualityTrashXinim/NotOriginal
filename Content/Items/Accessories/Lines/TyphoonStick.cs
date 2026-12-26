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
	/// <summary>Typhoon Stick, made from the Monsoon Stick: everything it does, stronger, and more.</summary>
	public class TyphoonStick : MonsoonStick
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.12f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Skyfall(p, Kit.Power(p, 4, 0.8f, W5Style.Electric, Affliction.Shock, 1), 3));
			Kit.Every(p, this, 1, 5f, () => Kit.Twister(p, Kit.Power(p, 4, 0.5f, W5Style.Water)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MonsoonStick>().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
