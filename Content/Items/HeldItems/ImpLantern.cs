using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.HeldItems
{
	/// <summary>Use: summons 3 fire spirits that hunt for 6s, dealing 16 damage, inflicting 1 Burn.</summary>
	public class ImpLantern : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 2, 0.6f, W5Style.Fire, Affliction.Burn, 1), 3, 6f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Might, 0.15f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.JungleSpores, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
