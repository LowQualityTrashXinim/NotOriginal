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
	/// <summary>Frostlash Rune (inspired by the Cool Whip): Hits tag enemies for 3 seconds; your hits on tagged enemies deal +8 damage; hits inflict Frostbite.</summary>
	public class FrostlashRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			bool tagged = st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount;
			st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 180;
			target.AddBuff(BuffID.Frostburn2, 180);
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount) {
				m.FlatBonusDamage += 8;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
