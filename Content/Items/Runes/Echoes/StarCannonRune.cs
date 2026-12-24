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
	/// <summary>Echo of the Star Cannon: While attacking, fires a falling star at your cursor every 0.75s (50% weapon damage).</summary>
	public class StarCannonRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.StarCannon;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 45)) Fire(p, ProjectileID.FallingStar, p.MountedCenter, Aim(p) * 14f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 8).AddTile<RuneEtcher>().Register();
		}
	}
}
