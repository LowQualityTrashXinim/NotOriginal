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
	/// <summary>Echo of the Electrosphere Launcher: Kills release an electrosphere missile (80% damage).</summary>
	public class ElectrosphereLauncherRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.ElectrosphereLauncher;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Fire(p, ProjectileID.ElectrosphereMissile, target.Center, Main.rand.NextVector2Unit() * 8f, Pct(dmg, 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.MartianConduitPlating, 15).AddTile<RuneEtcher>().Register();
		}
	}
}
