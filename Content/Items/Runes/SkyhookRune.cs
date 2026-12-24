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
	/// <summary>+15% damage to enemies in the air.</summary>
	public class SkyhookRune : Rune
	{
		public override int Tier => 2;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (target.noGravity || target.velocity.Y != 0f) m.SourceDamage += 0.15f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Feather, 5).AddIngredient(ItemID.SunplateBlock, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
