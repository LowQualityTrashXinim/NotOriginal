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
	/// <summary>Every 6th hit pulls nearby enemies toward the one you hit.</summary>
	public class GravityRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 6 != 0) return;
			foreach (NPC n in Near(target.Center, 8f, target.whoAmI)) {
				if (Boss(n) || n.knockBackResist <= 0f) continue;
				n.velocity += (target.Center - n.Center).SafeNormalize(Vector2.Zero) * 8f * n.knockBackResist;
			}
			Dusts(target.Center, DustID.PurpleTorch, 18, 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 3).AddIngredient(ItemID.Obsidian, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
