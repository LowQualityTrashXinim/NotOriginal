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
	/// <summary>Every 3s, sends a water tornado at the nearest enemy that drags enemies along, dealing 49 damage 4 times per second for 3s.</summary>
	public class HurricanePlume : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			if (Kit.Airborne(p)) Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Twister(p, Kit.Power(p, 4, 0.55f, W5Style.Water)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
