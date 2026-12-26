using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Getting hit gives you +30% Thorns and +10% damage for 6s and inflicts 3 Bleed on every enemy within 12 tiles (CD: 3s).</summary>
	public class BloodiedBannerSash : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 3f)) { Kit.Boost(p, Stat.Thorns, 0.3f, 6f); Kit.Boost(p, Stat.Damage, 0.1f, 6f); Kit.Miasma(p, 12f, Affliction.Bleed, 3, 4); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LifeFruit).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
