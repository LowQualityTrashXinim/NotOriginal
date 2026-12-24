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
	/// <summary>Projectile hits mark the enemy for 4 seconds: you deal 10% more to marked enemies.</summary>
	public class MarkRune : Rune
	{
		public override int Tier => 4;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (proj != null) st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 240;
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount) m.SourceDamage += 0.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofSight, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
