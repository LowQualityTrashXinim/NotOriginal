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
	/// <summary>Getting hit inflicts 3 Rot on every enemy within 8 tiles (CD: 3s).</summary>
	public class PoxMask : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.95f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 3f)) Kit.Miasma(p, 8f, Affliction.Rot, 3, 1);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 8).AddIngredient(ItemID.Cobweb, 20).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TinBar, 8).AddIngredient(ItemID.Cobweb, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
