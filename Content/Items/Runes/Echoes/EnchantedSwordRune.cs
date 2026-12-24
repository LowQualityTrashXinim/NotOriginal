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
	/// <summary>Echo of the Enchanted Sword: While attacking, fires an enchanted beam at your cursor every 0.833333s (50% weapon damage).</summary>
	public class EnchantedSwordRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.EnchantedSword;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 50)) Fire(p, ProjectileID.EnchantedBeam, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FallenStar, 3).AddIngredient(ItemID.Glass, 5).AddTile<RuneEtcher>().Register();
		}
	}
}
