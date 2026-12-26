using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Getting hit summons 3 moon spirits that hunt for 4s, dealing (31 + 105% of your defense) damage (CD: 2s).</summary>
	public class SpectralBulwarkPin : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Barrier, 70f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Spirits(p, Kit.Thorn(p, 4, 0.7f, W5Style.Lunar), 3, 4f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 16f)) return true;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
