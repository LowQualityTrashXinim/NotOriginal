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
	/// <summary>Plaguebearer's Satchel, made from the Toxicologist's Satchel: everything it does, stronger, and more.</summary>
	public class PlaguebearersSatchel : ToxicologistsSatchel
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.16f);
			Kit.Give(p, Stat.Lasting, 0.16f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.03f * Kit.Different(target);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 12f, 0.5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ToxicologistsSatchel>().AddIngredient(ItemID.Ectoplasm, 6).AddIngredient(ItemID.VialofVenom, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
