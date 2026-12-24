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
	/// <summary>Every 8th hit rings a bell that blasts everything nearby (100% damage).</summary>
	public class BellRune : Rune
	{
		public override int Tier => 2;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 8 != 0) return;
			Burst(p, target.Center, 5f, dmg, W5Style.Brass);
			Terraria.Audio.SoundEngine.PlaySound(SoundID.Item35, target.Center);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<EmberBronze>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
