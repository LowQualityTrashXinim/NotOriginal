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
	/// <summary>Echo of the Celebration: Kills release fireworks (60% damage).</summary>
	public class CelebrationRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.FireworksLauncher;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Ring(p, ProjectileID.RocketFireworkRed, target.Center, 3, 8f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FragmentSolar, 2).AddIngredient(ItemID.Confetti, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
