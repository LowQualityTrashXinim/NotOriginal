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
	/// <summary>Herbalist's Satchel, made from the Quack's Satchel: everything it does, stronger, and more.</summary>
	public class HerbalistsSatchel : QuacksSatchel
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.09f);
			Kit.Give(p, Stat.Lasting, 0.09f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.015f * Kit.Different(target);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<QuacksSatchel>().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.VilePowder, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<QuacksSatchel>().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.ViciousPowder, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
