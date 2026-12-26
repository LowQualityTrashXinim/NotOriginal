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
	/// <summary>Basilisk Tooth, made from the Viper Tooth: everything it does, stronger, and more.</summary>
	public class BasiliskTooth : ViperTooth
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.3f)) Kit.Afflict(p, target, Affliction.Toxin, 3, 3);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Miasma(p, 8f, Affliction.Toxin, 3, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ViperTooth>().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.DarkShard).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
