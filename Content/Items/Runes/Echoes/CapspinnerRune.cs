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
	/// <summary>Capspinner Rune (inspired by the Shroomerang): Kills release a mushroom boomerang (80% damage).</summary>
	public class CapspinnerRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Fire(p, ProjectileID.Shroomerang, target.Center, Main.rand.NextVector2Unit() * 10f, Pct(dmg, 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.GlowingMushroom, 15).AddTile<RuneEtcher>().Register();
		}
	}
}
