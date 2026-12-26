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
	/// <summary>Every 8th weapon hit fires 12 sound bolts in every direction, dealing 41 damage each.</summary>
	public class ConductorsBatonPin : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.1f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 8)) Kit.Ring(p, Kit.Power(p, 3, 0.8f, W5Style.Music), 12);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 10).AddIngredient(ItemID.PixieDust, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
