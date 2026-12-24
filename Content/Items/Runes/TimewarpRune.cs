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
	/// <summary>Kills add 1 second to all your active buffs.</summary>
	public class TimewarpRune : Rune
	{
		public override int Tier => 5;

		public override void OnKill(Player p, NPC target, Projectile proj, int dmg, RuneState st) {
			for (int i = 0; i < Player.MaxBuffs; i++) if (p.buffType[i] > 0 && !Main.debuff[p.buffType[i]] && p.buffTime[i] > 2) p.buffTime[i] += 60;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BlankRune>().AddIngredient(ItemID.LunarBar, 2).AddIngredient(ModContent.ItemType<CogAlloy>(), 4).AddTile<RuneEtcher>().Register();
		}
	}
}
