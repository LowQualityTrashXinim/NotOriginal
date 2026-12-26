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
	/// <summary>Every 4th weapon hit releases a steel blast around you, dealing (36 + 120% of your defense) damage within 8 tiles and gives you +8 defense for 4s.</summary>
	public class WarlordsStandardBadge : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 4)) { Kit.Nova(p, Kit.Thorn(p, 4, 0.8f, W5Style.Steel), 8f); Kit.Boost(p, Stat.Defense, 8f, 4f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 8).AddIngredient(ItemID.ChlorophyteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
