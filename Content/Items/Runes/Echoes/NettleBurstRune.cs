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
	/// <summary>Echo of the Nettle Burst: Kills release a nettle burst (60% damage).</summary>
	public class NettleBurstRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.NettleBurst;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Fire(p, ProjectileID.NettleBurstRight, target.Center, Main.rand.NextVector2Unit() * 6f, Pct(dmg, 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ChlorophyteBar, 2).AddIngredient(ItemID.Stinger, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
