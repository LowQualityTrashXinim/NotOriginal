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
	public class FrostburnToddy : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Buff => ModContent.BuffType<FrostburnToddyBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Blinkroot).AddIngredient(ItemID.SoulofLight).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Your weapon hits have a 25% chance to inflict 2 Frost and 2 Burn.</summary>
	public class FrostburnToddyBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Frost, Affliction.Burn, Kit.Power(p, 3, 1f, W5Style.Water), 6f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Chance(0.25f)) { Kit.Afflict(p, target, Affliction.Frost, 2, 3); Kit.Afflict(p, target, Affliction.Burn, 2, 3); }
		}
	}
}
