using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Echo of the Rainbow Crystal Staff: Hits have a 20% chance to set off a rainbow explosion on the enemy (60% damage).</summary>
	public class RainbowCrystalStaffRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.RainbowCrystalStaff;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.2f)) Fire(p, ProjectileID.RainbowCrystalExplosion, target.Center, Vector2.Zero, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentStardust, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
