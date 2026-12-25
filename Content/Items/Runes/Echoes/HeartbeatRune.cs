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
	/// <summary>Heartbeat Rune (inspired by the Pulse Bow): While attacking, fires a pulse bolt at your cursor every 0.67s (60% weapon damage).</summary>
	public class HeartbeatRune : Rune
	{
		public override int Tier => 4;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 40)) Fire(p, ProjectileID.PulseBolt, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.ShroomiteBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
