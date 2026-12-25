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
	/// <summary>Tripwire Rune (inspired by the Proximity Mine Launcher): Kills release a proximity mine (100% damage).</summary>
	public class TripwireRune : Rune
	{
		public override int Tier => 4;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Fire(p, ProjectileID.ProximityMineI, target.Center, Main.rand.NextVector2Unit() * 2f, Pct(dmg, 1.0f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Grenade, 15).AddIngredient(ItemID.Wire, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
