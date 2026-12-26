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
	public class QuicksilverPoison : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<QuicksilverPoisonBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.CrystalShard, 2).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+0.6% weapon damage for each affliction stack on the enemy, up to +15%.</summary>
	public class QuicksilverPoisonBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.AttackSpeed, 0.06f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += Math.Min(0.15f, 0.006f * Kit.Stacks(target));
		}
	}
}
