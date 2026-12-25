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
	/// <summary>Frostnip Rune (inspired by the Ice Blade): While attacking, fires an ice bolt at your cursor every 0.67s (45% weapon damage).</summary>
	public class FrostnipRune : Rune
	{

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.IceBolt, p.MountedCenter, Aim(p) * 11f, Pct(HeldDamage(p), 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.IceBlock, 20).AddIngredient(ItemID.Shiverthorn, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
