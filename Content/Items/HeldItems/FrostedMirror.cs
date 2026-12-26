using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: inflicts 4 Frost on every enemy within 12 tiles.</summary>
	public class FrostedMirror : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 12f, Affliction.Frost, 4, 1);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.92f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Shiverthorn, 4).AddIngredient(ItemID.Lens, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
