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
	public class RosethornCordial : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;
		protected override int Buff => ModContent.BuffType<RosethornCordialBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe(2).AddIngredient(ItemID.BottledWater, 2).AddIngredient(ItemID.Deathweed).AddIngredient(ItemID.VialofVenom).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit strikes the attacker or the nearest enemy for (67 + 225% of your defense) damage, inflicting 3 Bleed and heals 4 life (CD: 1s).</summary>
	public class RosethornCordialBuff : StylePotionBuff
	{
		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe && Kit.Ready(p, this, 0, 1f)) { Kit.Strike(p, foe, Kit.Thorn(p, 4, 1.5f, W5Style.Petal, Affliction.Bleed, 3)); Kit.Heal(p, 4); }
		}
	}
}
