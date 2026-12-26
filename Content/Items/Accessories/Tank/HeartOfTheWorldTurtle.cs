using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>A single hit can't take more than 35% of your max life.</summary>
	public class HeartOfTheWorldTurtle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 10f);
			Kit.Give(p, Stat.Life, 60f);
			Kit.Give(p, Stat.Thorns, 0.05f * (Kit.Style(p).life / 100));
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			m.ModifyHurtInfo += (ref Player.HurtInfo h) => h.Damage = Math.Min(h.Damage, (int)(p.statLifeMax2 * 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
