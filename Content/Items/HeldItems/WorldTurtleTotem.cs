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
	/// <summary>Use: releases a leaf blast around you, dealing (340 + 600% of your defense) damage within 24 tiles and throwing enemies back.</summary>
	public class WorldTurtleTotem : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;
		protected override int Cooldown => 18;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Thorn(p, 5, 4f, W5Style.Leaf), 24f, 12f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Life, 80f);
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			m.ModifyHurtInfo += (ref Player.HurtInfo h) => h.Damage = Math.Min(h.Damage, (int)(p.statLifeMax2 * 0.35f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
