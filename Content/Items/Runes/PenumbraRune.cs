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
	/// <summary>At night: +15% damage, and critical hits release 2 homing moths (40% damage).</summary>
	public class PenumbraRune : Rune
	{
		public override int Tier => 5;

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			if (!Main.dayTime) damage += 0.15f;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Main.dayTime || !hit.Crit) return;
			for (int i = 0; i < 2; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit() * 40f, Pct(dmg, 0.4f), W5Style.Void, 1, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<PenumbralSilk>(), 4).AddTile<RuneEtcher>().Register();
		}
	}
}
