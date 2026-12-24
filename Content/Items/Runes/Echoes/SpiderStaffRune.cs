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
	/// <summary>Echo of the Spider Staff: Hits have a 25% chance to inflict Venom.</summary>
	public class SpiderStaffRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.SpiderStaff;

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.25f)) target.AddBuff(BuffID.Venom, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SpiderFang, 6).AddTile<RuneEtcher>().Register();
		}
	}
}
