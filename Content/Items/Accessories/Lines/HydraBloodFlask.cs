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
	/// <summary>Hydra Blood Flask, made from the Troll Blood Flask: everything it does, stronger, and more.</summary>
	public class HydraBloodFlask : TrollBloodFlask
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 20f);
			Kit.Give(p, Stat.Regen, 1f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.15f, 5f);
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.08f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TrollBloodFlask>().AddIngredient(ItemID.ShadowScale, 6).AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<TrollBloodFlask>().AddIngredient(ItemID.TissueSample, 6).AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
