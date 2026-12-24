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
	/// <summary>+10% critical strike chance; critical hits inflict Ichor and Shadowflame.</summary>
	public class EclipseRune : Rune
	{
		public override int Tier => 5;

		public override void ModifyCrit(Player p, Item weapon, ref float crit, RuneState st) {
			crit += 10f;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!hit.Crit) return;
			target.AddBuff(BuffID.Ichor, 240);
			target.AddBuff(BuffID.ShadowFlame, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<PenumbralSilk>(), 2).AddIngredient(ItemID.BrokenHeroSword, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
