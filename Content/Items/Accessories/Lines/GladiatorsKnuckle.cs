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
	/// <summary>Gladiator's Knuckle, made from the Duelist's Knuckle: everything it does, stronger, and more.</summary>
	public class GladiatorsKnuckle : DuelistsKnuckle
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 6)) { Kit.Boost(p, Stat.Defense, 5f, 4f); Kit.Nova(p, Kit.Thorn(p, 2, 0.6f, W5Style.Brass), 5f); }
			if (Kit.Chance(0.1f) && Kit.Ready(p, this, 1, 1f)) Kit.Heal(p, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<DuelistsKnuckle>().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<DuelistsKnuckle>().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
