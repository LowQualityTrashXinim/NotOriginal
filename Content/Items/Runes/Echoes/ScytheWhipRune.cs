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
	/// <summary>Echo of the Dark Harvest: Hits tag enemies for 3 seconds; killing a tagged enemy releases a homing soul (80% damage).</summary>
	public class ScytheWhipRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.ScytheWhip;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			bool tagged = st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount;
			st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 180;
		}

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.8f), W5Style.Void, 1, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 4).AddIngredient(ItemID.SpookyWood, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
