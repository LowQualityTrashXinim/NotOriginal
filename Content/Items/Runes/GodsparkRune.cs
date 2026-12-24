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
	/// <summary>Every 20th hit brings down a pillar of light on the enemy (300% damage).</summary>
	public class GodsparkRune : Rune
	{
		public override int Tier => 5;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 20 != 0) return;
			Beam(p, target.Center - new Vector2(0f, 700f), target.Center + new Vector2(0f, 120f), Pct(dmg, 3f), W5Style.Light);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<Godspark>(), 2).AddIngredient(ItemID.LunarBar, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
