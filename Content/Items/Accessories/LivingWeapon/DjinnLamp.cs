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
	/// <summary>Every 4s, sends a sand tornado at the nearest enemy that drags enemies along, dealing 26 damage 4 times per second for 3s.</summary>
	public class DjinnLamp : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.1f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Twister(p, Kit.Power(p, 3, 0.5f, W5Style.Sand)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AncientBattleArmorMaterial).AddIngredient(ItemID.SoulofNight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
