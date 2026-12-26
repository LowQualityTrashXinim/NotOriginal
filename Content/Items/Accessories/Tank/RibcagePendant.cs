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
	/// <summary>Getting hit fires 6 bone bolts in every direction, dealing (3 + 75% of your defense) damage each (CD: 2s).</summary>
	public class RibcagePendant : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 20f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Ring(p, Kit.Thorn(p, 1, 0.5f, W5Style.Bone), 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 4).AddIngredient(ItemID.Shackle).AddTile(TileID.Anvils).Register();
		}
	}
}
