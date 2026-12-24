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
	/// <summary>Echo of the Volcano: Hits have a 12% chance to set off a fiery blast on the enemy (100% damage).</summary>
	public class FieryGreatswordRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.FieryGreatsword;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.12f)) Fire(p, ProjectileID.InfernoFriendlyBlast, target.Center, Vector2.Zero, Pct(dmg, 1.0f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
