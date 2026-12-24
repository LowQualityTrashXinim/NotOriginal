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
	/// <summary>Hits have a 25% chance to burst into 3 crystal shards (30% damage).</summary>
	public class CrystalRune : Rune
	{
		public override int Tier => 3;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (!Roll(0.25f)) return;
			for (int i = 0; i < 3; i++) Bolt(p, target.Center, target.Center + new Vector2(Main.rand.NextFloat(-1f, 1f), -1f) * 40f, Pct(dmg, 0.3f), W5Style.Light, 2, 8f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.CrystalShard, 10).AddIngredient(ItemID.SoulofLight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
