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
	/// <summary>Below half life: +15% damage and hits heal 2% of the damage dealt.</summary>
	public class BloodmoonRune : Rune
	{
		public override int Tier => 2;

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			if (p.statLife < p.statLifeMax2 / 2) damage += 0.15f;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (p.statLife < p.statLifeMax2 / 2 && Roll(0.5f)) p.Heal(System.Math.Max(1, dmg / 50));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Lens, 3).AddIngredient(ModContent.ItemType<WitheredPetal>(), 2).AddTile<RuneEtcher>().Register();
		}
	}
}
