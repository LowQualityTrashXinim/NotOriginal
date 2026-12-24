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
	/// <summary>Echo of the Shadowflame Knife: Hits have a 20% chance to fire a shadowflame knife at the enemy (45% damage).</summary>
	public class ShadowFlameKnifeRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.ShadowFlameKnife;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 1; i++) Fire(p, ProjectileID.ShadowFlameKnife, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.05f) * 14f, Pct(dmg, 0.45f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofNight, 3).AddIngredient(ModContent.ItemType<ShadowAntler>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
