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
	/// <summary>Saint's Cord, made from the Martyr's Cord: everything it does, stronger, and more.</summary>
	public class SaintsCord : MartyrsCord
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 35f);
			Kit.Give(p, Stat.Defense, 2f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.05f * Kit.Missing(p));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.25f)) Kit.Nova(p, Kit.Thorn(p, 4, 2.2f, W5Style.Light), 12f);
			if (p.statLife < p.statLifeMax2 / 2 && Kit.Ready(p, this, 1, 9f)) Kit.HealShare(p, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MartyrsCord>().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
