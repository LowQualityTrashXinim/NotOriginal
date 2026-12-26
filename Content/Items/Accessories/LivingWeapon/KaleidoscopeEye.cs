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
	/// <summary>Every 3s, bursts into 8 light rays 20 tiles long, dealing 54 damage each.</summary>
	public class KaleidoscopeEye : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Amount, 1f);
			Kit.Give(p, Stat.Reach, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Star(p, Kit.Power(p, 4, 0.6f, W5Style.Light), 8, 20f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
