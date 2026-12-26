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
	/// <summary>Use: gives you +25% damage and +40% Thorns for 8s and inflicts 4 Bleed on every enemy within 14 tiles.</summary>
	public class SacrificialChalice : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Boost(p, Stat.Damage, 0.25f, 8f) | Kit.Boost(p, Stat.Thorns, 0.4f, 8f) | Kit.Miasma(p, 14f, Affliction.Bleed, 4, 3);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 2f * Kit.Missing(p));
			Kit.Give(p, Stat.Life, 30f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.MythrilBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.OrichalcumBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
