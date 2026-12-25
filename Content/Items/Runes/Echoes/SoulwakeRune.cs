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
	/// <summary>Soulwake Rune (inspired by the Spectre Staff): Kills release lost souls (50% damage).</summary>
	public class SoulwakeRune : Rune
	{
		public override int Tier => 4;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Ring(p, ProjectileID.LostSoulFriendly, target.Center, 2, 8f, Pct(dmg, 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
