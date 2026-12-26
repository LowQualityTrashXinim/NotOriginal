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
	/// <summary>4 star orbs circle you at 9 tiles, dealing 28 damage.</summary>
	public class OrreryOrb : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 3, 0.55f, W5Style.Star), 4, 9f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.PixieDust, 12).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
