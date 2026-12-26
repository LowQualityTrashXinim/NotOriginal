using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class PrismskinElixir : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<PrismskinElixirBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>x0.88 projectile damage taken.</summary>
	public class PrismskinElixirBuff : StylePotionBuff
	{
		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.FromShot(m.DamageSource)) m.FinalDamage *= 0.88f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Star(p, Kit.Thorn(p, 3, 0.7f, W5Style.Light), 6, 14f);
		}
	}
}
