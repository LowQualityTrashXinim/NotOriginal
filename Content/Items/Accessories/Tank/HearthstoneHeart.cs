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
	/// <summary>Heals back 20% of the damage you take from hits over 6s.</summary>
	public class HearthstoneHeart : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 15f);
			Kit.Give(p, Stat.Regen, 0.5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.2f, 6f);
		}

		public override void OnDrink(Player p) {
			Kit.Boost(p, Stat.Defense, 6f, 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.Shackle).AddTile(TileID.Anvils).Register();
		}
	}
}
