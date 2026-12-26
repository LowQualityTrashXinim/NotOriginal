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
	/// <summary>x0.92 contact damage taken.</summary>
	public class BoneGorget : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) != null) m.FinalDamage *= 0.92f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.FossilOre, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
