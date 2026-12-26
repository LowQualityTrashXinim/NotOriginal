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
	/// <summary>Flagellant's Cord, made from the Penitent's Cord: everything it does, stronger, and more.</summary>
	public class FlagellantsCord : PenitentsCord
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 15f);
			Kit.Give(p, Stat.Defense, 1f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.03f * Kit.Missing(p));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.3f)) Kit.Nova(p, Kit.Thorn(p, 2, 1.4f, W5Style.Light), 8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenitentsCord>().AddIngredient(ItemID.FallenStar, 12).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
