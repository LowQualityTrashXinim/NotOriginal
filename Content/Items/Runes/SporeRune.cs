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
	/// <summary>Kills release a cloud of spores (60% damage).</summary>
	public class SporeRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Burst(p, target.Center, 3f, Pct(dmg, 0.6f), W5Style.Spore);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.GlowingMushroom, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
