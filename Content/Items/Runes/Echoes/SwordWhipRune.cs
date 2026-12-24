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
	/// <summary>Echo of the Durendal: Hits tag enemies for 3 seconds; your hits on tagged enemies deal +9 damage; +10% attack speed.</summary>
	public class SwordWhipRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.SwordWhip;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			bool tagged = st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount;
			st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 180;
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount) {
				m.FlatBonusDamage += 9;
			}
		}

		public override void UseSpeed(Player p, Item weapon, ref float mult, RuneState st) {
			mult *= 1.1f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HallowedBar, 4).AddTile<RuneEtcher>().Register();
		}
	}
}
