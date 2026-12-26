using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Your weapon hits have a 30% chance to inflict 2 Shock.</summary>
	public class ConductiveCollar : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Shock, Affliction.Frost, Kit.Power(p, 3, 1f, W5Style.Electric), 6f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Shock, 2, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.DarkShard).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
