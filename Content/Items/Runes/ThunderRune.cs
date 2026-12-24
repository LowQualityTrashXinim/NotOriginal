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
	/// <summary>Critical hits call lightning down on the enemy (100% damage).</summary>
	public class ThunderRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (hit.Crit) Beam(p, target.Center - new Vector2(Main.rand.NextFloat(-40f, 40f), 600f), target.Center, dmg, W5Style.Electric);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ModContent.ItemType<CogAlloy>(), 2).AddTile<RuneEtcher>().Register();
		}
	}
}
