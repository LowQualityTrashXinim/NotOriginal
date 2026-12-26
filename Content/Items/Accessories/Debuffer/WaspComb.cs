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
	/// <summary>Every 8th weapon hit summons 3 brass spirits that hunt for 4s, dealing 11 damage, inflicting 2 Toxin.</summary>
	public class WaspComb : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.05f);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 8)) Kit.Spirits(p, Kit.Power(p, 2, 0.4f, W5Style.Brass, Affliction.Toxin, 2), 3, 4f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.GoldBar, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.PlatinumBar, 8).AddIngredient(ItemID.Stinger, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
