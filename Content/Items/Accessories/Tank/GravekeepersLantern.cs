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
	/// <summary>For every 20% of your max life lost to hits, summons 4 moon spirits that hunt for 5s, dealing (20 + 120% of your defense) damage.</summary>
	public class GravekeepersLantern : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.2f)) Kit.Spirits(p, Kit.Thorn(p, 3, 0.8f, W5Style.Lunar), 4, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.CobaltBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 8).AddIngredient(ItemID.PalladiumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
