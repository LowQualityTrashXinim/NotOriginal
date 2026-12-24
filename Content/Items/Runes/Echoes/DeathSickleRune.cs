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
	/// <summary>Echo of the Death Sickle: While attacking, fires a death sickle at your cursor every 1s (70% weapon damage).</summary>
	public class DeathSickleRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.DeathSickle;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.DeathSickle, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
