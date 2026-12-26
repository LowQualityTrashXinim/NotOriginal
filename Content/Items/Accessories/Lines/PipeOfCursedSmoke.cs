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
	/// <summary>Pipe of Cursed Smoke, made from the Pipe of Brimstone: everything it does, stronger, and more.</summary>
	public class PipeOfCursedSmoke : PipeOfBrimstone
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.12f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.4f, () => Kit.Miasma(p, 11f, Affliction.Burn, 2, 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PipeOfBrimstone>().AddIngredient(ItemID.LivingFireBlock, 15).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
