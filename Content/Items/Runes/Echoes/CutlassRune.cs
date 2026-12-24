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
	/// <summary>Echo of the Cutlass: Kills have a 8% chance to drop their coins again.</summary>
	public class CutlassRune : ItemEchoRune
	{
		public override int Tier => 3;
		protected override int EchoItem => ItemID.Cutlass;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			if (Roll(0.08f) && target.value > 0f) Item.NewItem(Src(p), target.Hitbox, ItemID.CopperCoin, System.Math.Max(1, (int)target.value));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.GoldCoin, 3).AddTile<RuneEtcher>().Register();
		}
	}
}
