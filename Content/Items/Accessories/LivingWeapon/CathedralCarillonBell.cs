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
	/// <summary>Every 2.8s, releases a sound blast around you, dealing 81 damage within 14 tiles.</summary>
	public class CathedralCarillonBell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.8f, () => Kit.Nova(p, Kit.Power(p, 4, 0.9f, W5Style.Music), 14f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
