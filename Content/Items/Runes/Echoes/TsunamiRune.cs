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
	/// <summary>Echo of the Tsunami: While attacking, fires a wave of arrows every 1.16667s (35% weapon damage each).</summary>
	public class TsunamiRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.Tsunami;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 70)) Fan(p, ProjectileID.WoodenArrowFriendly, p.MountedCenter, Aim(p), 5, 0.35f, 14f, Pct(HeldDamage(p), 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.FishronWings, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
