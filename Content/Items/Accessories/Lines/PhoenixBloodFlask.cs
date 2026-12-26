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
	/// <summary>Phoenix Blood Flask, made from the Unicorn Blood Flask: everything it does, stronger, and more.</summary>
	public class PhoenixBloodFlask : UnicornBloodFlask
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 50f);
			Kit.Give(p, Stat.Regen, 2.5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.25f, 5f);
		}

		public override bool PreKill(Player p) {
			if (Kit.LastStand(p, 0.25f, 240f)) { return false; }
			return true;
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.16f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<UnicornBloodFlask>().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
