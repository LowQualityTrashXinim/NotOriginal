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
	/// <summary>Every 2.2s, fires 2 homing star bolts at the nearest enemies, dealing 7 damage each.</summary>
	public class GlowwormLantern : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Might, 0.08f);
			if (Kit.Night(p)) Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.2f, () => Kit.Volley(p, Kit.Power(p, 1, 0.5f, W5Style.Star), 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.Cobweb, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
