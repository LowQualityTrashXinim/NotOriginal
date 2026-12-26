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
	/// <summary>Use: bursts into 12 light rays 24 tiles long, dealing 62 damage each.</summary>
	public class CrystalBall : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 13;

		protected override bool Use(Player p) {
			return Kit.Star(p, Kit.Power(p, 3, 1.2f, W5Style.Light), 12, 24f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Reach, 0.25f);
			Kit.Give(p, Stat.Might, 0.1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
