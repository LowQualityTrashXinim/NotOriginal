using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: drops 4 lightning beams from the sky on random enemies, dealing 14 damage each.</summary>
	public class StormWeathervane : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Skyfall(p, Kit.Power(p, 1, 1f, W5Style.Electric), 4);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.5f, () => Kit.Skyfall(p, Kit.Power(p, 1, 1.2f, W5Style.Electric), 1));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Topaz, 6).AddIngredient(ItemID.Cobweb, 30).AddTile(TileID.Anvils).Register();
		}
	}
}
