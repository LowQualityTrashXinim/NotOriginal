using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Every 2.5s, releases a fire blast around you, dealing 9 damage within 6 tiles.</summary>
	public class FlintBox : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2.5f, () => Kit.Nova(p, Kit.Power(p, 1, 0.7f, W5Style.Fire), 6f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.15f)) Kit.Blast(p, target, Kit.Power(p, 1, 0.6f, W5Style.Fire), 4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
