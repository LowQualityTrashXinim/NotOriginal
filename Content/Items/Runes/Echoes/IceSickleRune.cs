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
	/// <summary>Echo of the Ice Sickle: While attacking, fires an ice sickle at your cursor every 1s (60% weapon damage).</summary>
	public class IceSickleRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.IceSickle;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 60)) Fire(p, ProjectileID.IceSickle, p.MountedCenter, Aim(p) * 8f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FrostCore, 1).AddIngredient(ItemID.SoulofNight, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
