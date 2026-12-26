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
	/// <summary>Every 6th weapon hit gives you +4 defense for 4s and releases a brass blast around you, dealing (3 + 75% of your defense) damage within 4 tiles.</summary>
	public class DuelistsKnuckle : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 6)) { Kit.Boost(p, Stat.Defense, 4f, 4f); Kit.Nova(p, Kit.Thorn(p, 1, 0.5f, W5Style.Brass), 4f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.IronBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.LeadBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.IronBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.LeadBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
