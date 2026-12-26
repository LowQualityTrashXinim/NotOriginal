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
	/// <summary>Champion's Knuckle, made from the Gladiator's Knuckle: everything it does, stronger, and more.</summary>
	public class ChampionsKnuckle : GladiatorsKnuckle
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 5)) { Kit.Boost(p, Stat.Defense, 7f, 4f); Kit.Nova(p, Kit.Thorn(p, 3, 0.8f, W5Style.Brass), 6f); }
			if (Kit.Chance(0.12f) && Kit.Ready(p, this, 1, 1f)) Kit.Heal(p, 3);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GladiatorsKnuckle>().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient<GladiatorsKnuckle>().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
