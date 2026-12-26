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
	public class CorpseReviver : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<CorpseReviverBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.Hellstone).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 25% chance to inflict 2 Rot.</summary>
	public class CorpseReviverBuff : StylePotionBuff
	{
		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) Kit.Afflict(p, target, Affliction.Rot, 2, 2);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Heal(p, 2);
		}
	}
}
