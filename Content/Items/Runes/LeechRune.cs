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
	/// <summary>Kills heal 3 life.</summary>
	public class LeechRune : Rune
	{

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			p.Heal(3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Lens, 2).AddIngredient(ItemID.Daybloom, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
