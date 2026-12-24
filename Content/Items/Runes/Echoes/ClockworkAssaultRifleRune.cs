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
	/// <summary>Echo of the Clockwork Assault Rifle: While attacking, fires a three-round burst every 0.75s (25% weapon damage each).</summary>
	public class ClockworkAssaultRifleRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.ClockworkAssaultRifle;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			if (Attacking(p) && Cool(st, 45)) for (int i = -1; i <= 1; i++) Fire(p, ProjectileID.Bullet, p.MountedCenter, Aim(p).RotatedBy(i * 0.05f) * (14f + i), Pct(HeldDamage(p), 0.25f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofLight, 2).AddIngredient(ModContent.ItemType<CogAlloy>(), 1).AddTile<RuneEtcher>().Register();
		}
	}
}
