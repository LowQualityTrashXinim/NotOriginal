using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes.Echoes
{
	/// <summary>Echo of the Katana: +40% damage to enemies at full life.</summary>
	public class KatanaRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.Katana;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (target.life >= target.lifeMax) m.SourceDamage += 0.4f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup(RecipeGroupID.IronBar, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
