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
	public class MoltenSkinDraught : StylePotion
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Buff => ModContent.BuffType<MoltenSkinDraughtBuff>();
		protected override int Minutes => 6;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn).AddIngredient(ItemID.Bone, 3).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Getting hit releases a fire blast around you, dealing (12 + 135% of your defense) damage within 7 tiles, inflicting 2 Burn (CD: 1.5s).</summary>
	public class MoltenSkinDraughtBuff : StylePotionBuff
	{
		protected override void Apply(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Nova(p, Kit.Thorn(p, 2, 0.9f, W5Style.Fire, Affliction.Burn, 2), 7f);
		}
	}
}
