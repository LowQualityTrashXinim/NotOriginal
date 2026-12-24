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
	/// <summary>Echo of the Meteor Staff: Hits have a 25% chance to call a meteor down from the sky onto the enemy (80% damage).</summary>
	public class MeteorStaffRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.MeteorStaff;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.25f) || !Cool(st, 30)) return;
			for (int i = 0; i < 1; i++) FromSky(p, ProjectileID.Meteor1, target.Center, 14f, Pct(dmg, 0.8f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.MeteoriteBar, 4).AddIngredient(ItemID.SoulofLight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
