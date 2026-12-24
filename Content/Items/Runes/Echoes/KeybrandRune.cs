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
	/// <summary>Echo of the Keybrand: +25% damage to enemies below 30% life.</summary>
	public class KeybrandRune : ItemEchoRune
	{
		public override int Tier => 4;
		protected override int EchoItem => ItemID.Keybrand;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (target.life < target.lifeMax * 0.3f) m.SourceDamage += 0.25f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.GoldenKey, 1).AddIngredient(ItemID.Ectoplasm, 2).AddTile<RuneEtcher>().Register();
		}
	}
}
