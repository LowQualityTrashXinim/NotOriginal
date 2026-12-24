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
	/// <summary>Echo of the Breaker Blade: +30% damage to enemies above 80% life.</summary>
	public class BreakerBladeRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.BreakerBlade;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (target.life > target.lifeMax * 0.8f) m.SourceDamage += 0.3f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddRecipeGroup("NotOriginal:AdamantiteBar", 2).AddTile<RuneEtcher>().Register();
		}
	}
}
