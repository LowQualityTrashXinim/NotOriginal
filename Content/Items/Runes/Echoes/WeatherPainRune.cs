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
	/// <summary>Echo of the Weather Pain: Kills release a tiny tornado (50% damage).</summary>
	public class WeatherPainRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.WeatherPain;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Fire(p, ProjectileID.WeatherPainShot, target.Center, Main.rand.NextVector2Unit() * 3f, Pct(dmg, 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Cloud, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
