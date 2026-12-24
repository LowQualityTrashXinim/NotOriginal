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
	/// <summary>Every 5th hit arcs to another enemy for 50% of the damage.</summary>
	public class SparkRune : Rune
	{

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (++st.A % 5 != 0) return;
			NPC o = Near(target.Center, 20f, target.whoAmI).Find(n => n.CanBeChasedBy());
			if (o != null) Beam(p, target.Center, o.Center, Pct(dmg, 0.5f), W5Style.Electric);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:CopperBar", 3).AddIngredient(ItemID.FallenStar, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
