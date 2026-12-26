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
	/// <summary>Heals back 10% of the damage you take from hits over 5s.</summary>
	public class TrollBloodFlask : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 10f);
			Kit.Give(p, Stat.Regen, 0.5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.1f, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Lens, 3).AddIngredient(ItemID.StoneBlock, 50).AddTile(TileID.Anvils).Register();
		}
	}
}
