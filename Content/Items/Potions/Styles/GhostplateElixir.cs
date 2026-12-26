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
	public class GhostplateElixir : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<GhostplateElixirBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.SoulofSight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>x0.94 contact damage taken.</summary>
	public class GhostplateElixirBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Barrier, 80f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) != null) m.FinalDamage *= 0.94f;
		}
	}
}
