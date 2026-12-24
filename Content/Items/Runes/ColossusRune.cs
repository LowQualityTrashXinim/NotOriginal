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
	/// <summary>Every 12th hit pounds the ground with a fist (150% damage).</summary>
	public class ColossusRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 12 == 0) Burst(p, target.Center, 7f, Pct(dmg, 1.5f), W5Style.Steel);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LihzahrdPowerCell, 1).AddIngredient(ModContent.ItemType<Thornhide>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
