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
	/// <summary>Echo of the Firecracker: Hits tag enemies; hitting a tagged enemy within 3 seconds makes it explode (80% damage).</summary>
	public class FireWhipRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.FireWhip;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			bool tagged = st.Marks.TryGetValue(target.whoAmI, out int until) && until > Main.GameUpdateCount;
			if (tagged) {
				st.Marks.Remove(target.whoAmI);
				Burst(p, target.Center, 3f, Pct(dmg, 0.8f), W5Style.Fire);
			}
			else st.Marks[target.whoAmI] = (int)Main.GameUpdateCount + 180;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.HellstoneBar, 4).AddIngredient(ItemID.SoulofLight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
