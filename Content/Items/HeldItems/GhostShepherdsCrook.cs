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
	/// <summary>Use: summons 7 moon spirits that hunt for 6s, dealing 62 damage.</summary>
	public class GhostShepherdsCrook : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 4, 0.7f, W5Style.Lunar), 7, 6f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spirits(p, Kit.Power(p, 4, 0.6f, W5Style.Lunar), 1, 4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.Cog, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
