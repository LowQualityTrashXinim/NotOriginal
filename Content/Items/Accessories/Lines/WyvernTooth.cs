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
	/// <summary>Wyvern Tooth, made from the Basilisk Tooth: everything it does, stronger, and more.</summary>
	public class WyvernTooth : BasiliskTooth
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.12f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.35f)) Kit.Afflict(p, target, Affliction.Toxin, 4, 4);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 10f, Affliction.Toxin, 4, 4);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BasiliskTooth>().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
