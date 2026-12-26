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
	/// <summary>Every 3s, drops 1 lightning beam from the sky on random enemies, dealing 21 damage.</summary>
	public class LittleThundercloudBottle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			if (Kit.Airborne(p)) Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Skyfall(p, Kit.Power(p, 1, 1.5f, W5Style.Electric), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.GoldBar, 4).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.PlatinumBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
