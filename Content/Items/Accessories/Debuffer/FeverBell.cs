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
	/// <summary>Every 4s, bursts up to 5 enemies that have both Burn and Toxin, dealing 33 damage within 5 tiles of each.</summary>
	public class FeverBell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.React(p, Affliction.Burn, Affliction.Toxin, Kit.Power(p, 2, 1.2f, W5Style.Fire), 5f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.2f)) Kit.Afflict(p, target, Affliction.Burn, 1, 2);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Obsidian, 10).AddTile(TileID.Anvils).Register();
		}
	}
}
