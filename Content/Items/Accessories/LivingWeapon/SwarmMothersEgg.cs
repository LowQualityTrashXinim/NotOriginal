using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.LivingWeapon
{
	/// <summary>Killing an enemy summons 1 spore spirit that hunts for 5s, dealing 62 damage.</summary>
	public class SwarmMothersEgg : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Amount, 1f);
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Spirits(p, Kit.Power(p, 4, 0.7f, W5Style.Spore), 1, 5f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.SoulofMight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
