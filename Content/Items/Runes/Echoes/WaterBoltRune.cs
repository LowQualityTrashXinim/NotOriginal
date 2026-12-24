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
	/// <summary>Echo of the Water Bolt: While attacking, fires three bouncing water bolts every 2s (50% weapon damage each).</summary>
	public class WaterBoltRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.WaterBolt;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 120)) Fan(p, ProjectileID.WaterBolt, p.MountedCenter, Aim(p), 3, 0.2f, 6f, Pct(HeldDamage(p), 0.5f));
			p.manaCost -= 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Book, 1).AddIngredient(ItemID.WaterBucket, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
