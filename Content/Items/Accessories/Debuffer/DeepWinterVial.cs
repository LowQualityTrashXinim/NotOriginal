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
	/// <summary>Every 3s, inflicts 2 Frost on every enemy within 10 tiles.</summary>
	public class DeepWinterVial : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Miasma(p, 10f, Affliction.Frost, 2, 2));
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.94f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.IceBlock, 50).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
