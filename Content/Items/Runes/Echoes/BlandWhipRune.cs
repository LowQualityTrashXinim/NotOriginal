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
	/// <summary>Echo of the Leather Whip: Hits tag enemies for 3 seconds; your hits on tagged enemies deal +4 damage.</summary>
	public class BlandWhipRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.BlandWhip;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			bool tagged = st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount;
			st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 180;
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount) {
				m.FlatBonusDamage += 4;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Leather, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
