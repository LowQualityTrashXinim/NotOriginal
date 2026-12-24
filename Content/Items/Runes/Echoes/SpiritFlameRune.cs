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
	/// <summary>Echo of the Spirit Flame: Getting hit releases spirit flames around you (50% weapon damage).</summary>
	public class SpiritFlameRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.SpiritFlame;

		public override void OnHurt(Player p, Player.HurtInfo info, RuneState st) {
			if (Cool(st, 90)) Ring(p, ProjectileID.SpiritFlame, p.Center, 4, 4f, Pct(HeldDamage(p), 0.5f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Bone, 10).AddIngredient(ItemID.Torch, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
