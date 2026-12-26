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
	/// <summary>Use: summons 5 petal spirits that hunt for 6s, dealing 31 damage.</summary>
	public class PixieScepter : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 3, 0.6f, W5Style.Petal), 5, 6f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Volley(p, Kit.Power(p, 3, 0.55f, W5Style.Petal), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PixieDust, 10).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
