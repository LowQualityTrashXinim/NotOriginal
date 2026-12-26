using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Satchel of the Final Cure, made from the Plaguebearer's Satchel: everything it does, stronger, and more.</summary>
	public class SatchelOfTheFinalCure : PlaguebearersSatchel
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.25f);
			Kit.Give(p, Stat.Lasting, 0.25f);
			Kit.Give(p, Stat.Stacks, 4f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.04f * Kit.Different(target);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 18f, 1f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PlaguebearersSatchel>().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
