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
	/// <summary>Warlord's Knuckle, made from the Champion's Knuckle: everything it does, stronger, and more.</summary>
	public class WarlordsKnuckle : ChampionsKnuckle
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Damage, 0.01f * (Kit.Style(p).defense / 10));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 5)) { Kit.Boost(p, Stat.Defense, 9f, 4f); Kit.Nova(p, Kit.Thorn(p, 4, 1f, W5Style.Brass), 8f); }
			if (Kit.Chance(0.15f) && Kit.Ready(p, this, 1, 1f)) Kit.Heal(p, 5);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ChampionsKnuckle>().AddIngredient(ItemID.Cog, 20).AddIngredient(ItemID.SpectreBar, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
