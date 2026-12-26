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
	/// <summary>Use: releases a ice blast around you, dealing (41 + 240% of your defense) damage within 16 tiles, inflicting 5 Frost.</summary>
	public class FrozenReliquary : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Thorn(p, 3, 1.6f, W5Style.Ice, Affliction.Frost, 5), 16f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Nova(p, Kit.Thorn(p, 3, 0.8f, W5Style.Ice, Affliction.Frost, 2), 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.FrostCore).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
