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
	/// <summary>Tooth of Jormungandr, made from the Wyvern Tooth: everything it does, stronger, and more.</summary>
	public class ToothOfJormungandr : WyvernTooth
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.2f);
			Kit.Give(p, Stat.Stacks, 5f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.45f)) Kit.Afflict(p, target, Affliction.Toxin, 5, 5);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 14f, Affliction.Toxin, 6, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WyvernTooth>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
