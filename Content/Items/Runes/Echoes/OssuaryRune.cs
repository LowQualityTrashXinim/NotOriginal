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
	/// <summary>Ossuary Rune (inspired by the Marrow): While attacking, fires a bone arrow at your cursor every 0.5s (45% weapon damage).</summary>
	public class OssuaryRune : Rune
	{
		public override int Tier => 3;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 30)) Fire(p, ProjectileID.BoneArrow, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.SoulofNight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
