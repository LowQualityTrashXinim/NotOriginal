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
	/// <summary>Hoarfrost Pin, made from the Icicle Pin: everything it does, stronger, and more.</summary>
	public class HoarfrostPin : IciclePin
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Frost, 2, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<IciclePin>().AddIngredient(ItemID.IceBlock, 50).AddIngredient(ItemID.JungleSpores, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
