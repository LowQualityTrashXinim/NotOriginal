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
	/// <summary>Every 2s, inflicts 2 Hex on every enemy within 25 tiles.</summary>
	public class MoonblightEye : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.2f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 25f, Affliction.Hex, 2, 5));
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.85f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentNebula, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
