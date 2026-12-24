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
	/// <summary>Echo of the Light's Bane: Hits have a 20% chance to inflict Shadowflame.</summary>
	public class LightsBaneRune : ItemEchoRune
	{
		public override int Tier => 2;
		protected override int EchoItem => ItemID.LightsBane;

		public override void UpdateHeld(Player p, Item weapon, RuneState st) {
			p.GetDamage(DamageClass.Melee) += 0.05f;
		}

		public override void OnHit(Player p, NPC target, Projectile proj, NPC.HitInfo hit, int dmg, RuneState st) {
			if (Roll(0.2f)) target.AddBuff(BuffID.ShadowFlame, 180);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddRecipeGroup("NotOriginal:EvilBar", 4).AddTile<RuneEtcher>().Register();
		}
	}
}
