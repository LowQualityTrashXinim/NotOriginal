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
	public class ChainReactionFlask : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<ChainReactionFlaskBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Fireblossom).AddIngredient(ItemID.FragmentStardust).AddIngredient(ItemID.Moonglow).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Hitting an enemy with 20 or more affliction stacks spreads 40% of its afflictions to enemies within 14 tiles and detonates its afflictions, dealing 80% of their remaining damage at once (CD: 4s).</summary>
	public class ChainReactionFlaskBuff : StylePotionBuff
	{
		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 20 && Kit.Ready(p, this, 0, 4f)) { Kit.Spread(p, target, 14f, 0.4f); Kit.Detonate(p, target, 0.8f); }
		}
	}
}
