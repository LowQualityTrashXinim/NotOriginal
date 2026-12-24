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
	/// <summary>Hits ignore 12 defense; +20% critical damage against enemies with 30 or more defense.</summary>
	public class CrushingRune : Rune
	{
		public override int Tier => 4;

		public override void ModifyHit(Player p, NPC target, Projectile proj, ref NPC.HitModifiers m, RuneState st) {
			m.ArmorPenetration += 12;
			if (target.defense >= 30) m.CritDamage += 0.2f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.SoulofMight, 4).AddRecipeGroup("NotOriginal:AdamantiteBar", 3).AddTile<RuneEtcher>().Register();
		}
	}
}
