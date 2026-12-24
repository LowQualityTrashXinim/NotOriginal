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
	/// <summary>Echo of the Snowman Cannon: While attacking, fires a snowman rocket at your cursor every 1.33333s (90% weapon damage).</summary>
	public class SnowmanCannonRune : ItemEchoRune
	{
		public override int Tier => 5;
		protected override int EchoItem => ItemID.SnowmanCannon;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 80)) Fire(p, ProjectileID.RocketSnowmanI, p.MountedCenter, Aim(p) * 10f, Pct(HeldDamage(p), 0.9f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SnowBlock, 40).AddIngredient(ItemID.FrostCore, 1).AddTile<RuneEtcher>().Register();
		}
	}
}
