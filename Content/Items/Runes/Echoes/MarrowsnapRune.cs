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
	/// <summary>Marrowsnap Rune (inspired by the Bone Sword): Kills release crossbones (40% damage).</summary>
	public class MarrowsnapRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			Ring(p, ProjectileID.BoneGloveProj, target.Center, 3, 11f, Pct(dmg, 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Bone, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
