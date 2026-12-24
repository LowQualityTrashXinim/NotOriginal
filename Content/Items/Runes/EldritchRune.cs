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
	/// <summary>20% of your damage ignores defense; hits have a 10% chance to fire an eldritch bolt (70% damage).</summary>
	public class EldritchRune : Rune
	{
		public override int Tier => 5;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			var s = p.ModPlayerStats();
			s.TrueDamage_Melee += 0.2f;
			s.TrueDamage_Range += 0.2f;
			s.TrueDamage_Magic += 0.2f;
			s.TrueDamage_Summon += 0.2f;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.1f)) Bolt(p, p.Center, target.Center, Pct(dmg, 0.7f), W5Style.Spore, 1, 12f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<EldritchSigil>(), 3).AddTile<RuneEtcher>().Register();
		}
	}
}
