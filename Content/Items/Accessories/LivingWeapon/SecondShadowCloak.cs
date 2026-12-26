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
	/// <summary>Every 2s, fires 2 homing ink bolts at the nearest enemies, dealing 26 damage each.</summary>
	public class SecondShadowCloak : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Volley(p, Kit.Power(p, 3, 0.5f, W5Style.Ink), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
