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
	/// <summary>Echo of the Christmas Tree Sword: Hits have a 20% chance to fire ornaments at the enemy (40% damage).</summary>
	public class ChristmasTreeSwordRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.ChristmasTreeSword;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.2f)) return;
			for (int i = 0; i < 3; i++) Fire(p, ProjectileID.OrnamentFriendly, p.MountedCenter, (target.Center - p.MountedCenter).SafeNormalize(Vector2.UnitX).RotatedByRandom(0.25f) * 8f, Pct(dmg, 0.4f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Present, 1).AddIngredient(ItemID.BorealWood, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
