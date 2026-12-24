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
	/// <summary>Echo of the Sanguine Staff: Hits have a 15% chance to heal 3 life.</summary>
	public class SanguineStaffRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.SanguineStaff;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.15f)) p.Heal(3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilChunk", 5).AddIngredient(ItemID.SoulofNight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
