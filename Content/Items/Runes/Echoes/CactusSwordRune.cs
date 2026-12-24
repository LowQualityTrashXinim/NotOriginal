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
	/// <summary>Echo of the Cactus Sword: Getting hit releases cactus spikes around you (50% weapon damage).</summary>
	public class CactusSwordRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.CactusSword;

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			if (Cool(st, 60)) Ring(p, ProjectileID.RollingCactusSpike, p.Center, 8, 9f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Cactus, 20).AddTile<RuneEtcher>().Register();
		}
	}
}
