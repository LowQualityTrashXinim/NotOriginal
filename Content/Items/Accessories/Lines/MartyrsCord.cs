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
	/// <summary>Martyr's Cord, made from the Flagellant's Cord: everything it does, stronger, and more.</summary>
	public class MartyrsCord : FlagellantsCord
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 25f);
			Kit.Give(p, Stat.Defense, 1.5f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.04f * Kit.Missing(p));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.25f)) Kit.Nova(p, Kit.Thorn(p, 3, 1.8f, W5Style.Light), 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FlagellantsCord>().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
