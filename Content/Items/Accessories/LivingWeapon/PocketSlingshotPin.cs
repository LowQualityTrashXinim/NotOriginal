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
	/// <summary>Every 1.4s, fires 1 long-range bone bolt at the nearest enemies, dealing 9 damage, more the farther they fly.</summary>
	public class PocketSlingshotPin : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Volley(p, Kit.Power(p, 1, 0.7f, W5Style.Bone), 1, Flight.Sniper));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 4).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
