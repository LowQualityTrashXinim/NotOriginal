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
	/// <summary>Use: releases a brass blast around you, dealing 41 damage within 16 tiles, inflicting 5 Rot.</summary>
	public class IchorThurible : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Nova(p, Kit.Power(p, 3, 0.8f, W5Style.Brass, Affliction.Rot, 5), 16f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 11f, Affliction.Rot, 2, 3));
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.93f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.CursedFlame, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 10).AddIngredient(ItemID.Ichor, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.CursedFlame, 10).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 10).AddIngredient(ItemID.Ichor, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
