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
	/// <summary>After getting hit you vanish for 2 seconds; your next hit deals 40% more.</summary>
	public class ShadeRune : Rune
	{
		public override int Tier => 3;

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			st.A = 120;
		}

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (st.A > 0) {
				st.A--;
				p.ModPlayerStats().Hide = true;
				p.aggro -= 1500;
			}
		}

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (st.A > 0) {
				m.SourceDamage += 0.4f;
				st.A = 0;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 4).AddIngredient(ModContent.ItemType<MirrorEssence>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
