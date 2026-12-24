using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Tiles;

namespace NotOriginal.Content.Items.Runes
{
	/// <summary>Non-boss enemies below 10% life die on hit.</summary>
	public class HeadsmanRune : Rune
	{
		public override int Tier => 2;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			if (!Boss(target) && target.realLife < 0 && target.life < target.lifeMax * 0.1f) m.SetInstantKill();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ModContent.ItemType<ShadowAntler>(), 2).AddIngredient(ItemID.Bone, 10).AddTile<RuneEtcher>().Register();
		}
	}
}
