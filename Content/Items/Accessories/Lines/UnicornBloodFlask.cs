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
	/// <summary>Unicorn Blood Flask, made from the Hydra Blood Flask: everything it does, stronger, and more.</summary>
	public class UnicornBloodFlask : HydraBloodFlask
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 35f);
			Kit.Give(p, Stat.Regen, 1.5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			Kit.Mend(p, info.Damage * 0.2f, 5f);
		}

		public override void ModifyPotion(Player p, ref int heal) {
			heal = (int)(heal * 1.12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HydraBloodFlask>().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.CobaltBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<HydraBloodFlask>().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.PalladiumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
