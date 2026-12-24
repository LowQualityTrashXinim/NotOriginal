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
	/// <summary>Kills throw 3 bones at nearby enemies (40% damage).</summary>
	public class BoneRune : Rune
	{
		public override int Tier => 2;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			foreach (NPC n in Near(target.Center, 20f, target.whoAmI).GetRange(0, System.Math.Min(3, Near(target.Center, 20f, target.whoAmI).Count))) Bolt(p, target.Center, n.Center, Pct(dmg, 0.4f), W5Style.Bone, 0, 11f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Bone, 30).AddIngredient(ModContent.ItemType<CursedMarrow>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
