using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>Kills release 3 homing spores (40% damage).</summary>
	public class MyceliumRune : Rune
	{
		public override int Tier => 2;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			for (int i = 0; i < 3; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 50f, Pct(dmg, 0.4f), W5Style.Spore, 1, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<GlowcapFiber>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
