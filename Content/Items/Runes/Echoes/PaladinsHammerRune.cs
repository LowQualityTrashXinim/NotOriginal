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
	/// <summary>Echo of the Paladin's Hammer: While attacking, fires a holy hammer at your cursor every 1.33333s (90% weapon damage).</summary>
	public class PaladinsHammerRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.PaladinsHammer;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 80)) Fire(p, ProjectileID.PaladinsHammerFriendly, p.MountedCenter, Aim(p) * 13f, Pct(HeldDamage(p), 0.9f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Ectoplasm, 2).AddIngredient(ItemID.HallowedBar, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
