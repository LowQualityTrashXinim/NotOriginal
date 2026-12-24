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
	/// <summary>+10% critical strike chance; critical hits deal 25% more.</summary>
	public class StarlitRune : Rune
	{
		public override int Tier => 5;

		public override void ModifyCrit(Player p, Item weapon, ref float crit, RuneState st) {
			crit += 10f;
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			m.CritDamage += 0.25f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<StarlitPlume>(), 4).AddTile<RuneEtcher>().Register();
		}
	}
}
