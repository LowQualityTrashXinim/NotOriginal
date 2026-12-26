using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>+3% weapon damage for each different affliction on the enemy.</summary>
	public class AlchemistsLedger : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.12f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.03f * Kit.Different(target);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.ShadowScale, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Obsidian, 20).AddIngredient(ItemID.TissueSample, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
