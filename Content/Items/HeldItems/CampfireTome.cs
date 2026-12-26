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
	/// <summary>Use: releases a fire blast around you, dealing 22 damage within 10 tiles, inflicting 2 Burn.</summary>
	public class CampfireTome : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 1;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Power(p, 1, 1.6f, W5Style.Fire, Affliction.Burn, 2), 10f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Nova(p, Kit.Power(p, 1, 0.6f, W5Style.Fire), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Fireblossom, 3).AddIngredient(ItemID.Lens, 3).AddTile(TileID.Anvils).Register();
		}
	}
}
