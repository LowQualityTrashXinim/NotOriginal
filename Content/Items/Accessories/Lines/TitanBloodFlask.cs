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
	/// <summary>Titan Blood Flask, made from the Phoenix Blood Flask: everything it does, stronger, and more.</summary>
	public class TitanBloodFlask : PhoenixBloodFlask
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 80f);
			Kit.Give(p, Stat.Regen, 4f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.35f, 5f);
		}

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.5f, 180f)) { return false; }
			return true;
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.25f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PhoenixBloodFlask>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
