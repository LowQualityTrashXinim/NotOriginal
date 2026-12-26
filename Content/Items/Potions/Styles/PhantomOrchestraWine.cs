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
	public class PhantomOrchestraWine : StylePotion
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<PhantomOrchestraWineBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Waterleaf).AddIngredient(ItemID.LunarTabletFragment).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 3s, releases a sound blast around you, dealing 81 damage within 15 tiles.</summary>
	public class PhantomOrchestraWineBuff : StylePotionBuff
	{
		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Nova(p, Kit.Power(p, 4, 0.9f, W5Style.Music), 15f));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 1, 10)) Kit.Ring(p, Kit.Power(p, 4, 0.7f, W5Style.Music), 12);
		}
	}
}
