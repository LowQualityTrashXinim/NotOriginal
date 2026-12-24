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
	/// <summary>Echo of the Blood Butcherer: Hits have a 35% chance to inflict Blood Butchered.</summary>
	public class BloodButchererRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.BloodButcherer;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.35f)) target.AddBuff(BuffID.BloodButcherer, 300);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilBar", 4).AddTile<RuneEtcher>().Register();
		}
	}
}
