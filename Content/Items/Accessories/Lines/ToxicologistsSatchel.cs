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
	/// <summary>Toxicologist's Satchel, made from the Herbalist's Satchel: everything it does, stronger, and more.</summary>
	public class ToxicologistsSatchel : HerbalistsSatchel
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.12f);
			Kit.Give(p, Stat.Lasting, 0.12f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.02f * Kit.Different(target);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spread(p, target, 10f, 0.3f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<HerbalistsSatchel>().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.SoulofNight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
