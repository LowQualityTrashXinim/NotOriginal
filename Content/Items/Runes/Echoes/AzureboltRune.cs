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
	/// <summary>Azurebolt Rune (inspired by the Sapphire Staff): While attacking, fires a sapphire bolt at your cursor every 0.52s (44% weapon damage).</summary>
	public class AzureboltRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 31)) Fire(p, ProjectileID.SapphireBolt, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.44f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Sapphire, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
