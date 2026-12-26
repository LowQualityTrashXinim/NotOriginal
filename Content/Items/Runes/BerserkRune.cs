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
	/// <summary>+1% damage for every 2% of life you are missing (up to +40%).</summary>
	public class BerserkRune : Rune
	{
		public override int Tier => 4;

		public override void ModifyDamage(Player p, Item weapon, ref StatModifier damage, RuneState st) {
			float missing = 1f - (float)p.statLife / p.statLifeMax2;
			// Living On Edge already rewards low life, so the rune gives half as much there.
			damage += System.Math.Min(0.4f, missing * 0.5f) * (Common.Edge.EdgeSystem.Active ? 0.5f : 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 3).AddIngredient(ModContent.ItemType<FleshboundSinew>(), 2).AddTile<RuneEtcher>().Register();
		}
	}
}
