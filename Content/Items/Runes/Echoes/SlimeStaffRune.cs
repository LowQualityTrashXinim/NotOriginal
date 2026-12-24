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
	/// <summary>Echo of the Slime Staff: Hits have a 40% chance to inflict Slimed.</summary>
	public class SlimeStaffRune : ItemEchoRune
	{
		protected override int EchoItem => ItemID.SlimeStaff;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.maxMinions += 1;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.4f)) target.AddBuff(BuffID.Slimed, 240);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.Gel, 30).AddTile<RuneEtcher>().Register();
		}
	}
}
