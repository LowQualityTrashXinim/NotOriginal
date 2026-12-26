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
	/// <summary>Getting hit releases a bone blast around you, dealing (5 + 120% of your defense) damage within 5 tiles and throwing enemies back (CD: 2s).</summary>
	public class BoarTuskCollar : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Thorns, 0.1f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 1, 0.8f, W5Style.Bone), 5f, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AntlionMandible, 4).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
		}
	}
}
