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
	/// <summary>For every 25% of your max life lost to hits, releases a sand blast around you, dealing (11 + 240% of your defense) damage within 8 tiles.</summary>
	public class SandstoneIdol : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.25f)) Kit.Nova(p, Kit.Thorn(p, 1, 1.6f, W5Style.Sand), 8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SandBlock, 50).AddIngredient(ItemID.Wood, 60).AddTile(TileID.Anvils).Register();
		}
	}
}
