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
	/// <summary>+14% Tempo.</summary>
	public class TickingMetronome : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Tempo, 0.14f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
