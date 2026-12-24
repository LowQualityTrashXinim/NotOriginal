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
	/// <summary>Echo of the Unholy Trident: While attacking, fires an unholy trident at your cursor every 0.75s (60% weapon damage).</summary>
	public class UnholyTridentRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.UnholyTrident;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 45)) Fire(p, ProjectileID.UnholyTridentFriendly, p.MountedCenter, Aim(p) * 12f, Pct(HeldDamage(p), 0.6f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofFright, 2).AddIngredient(ItemID.Obsidian, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
