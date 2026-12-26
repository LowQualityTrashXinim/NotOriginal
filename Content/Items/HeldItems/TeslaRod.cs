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
	/// <summary>Use: sends a lightning beam through up to 12 enemies, dealing 99 damage each, inflicting 2 Shock.</summary>
	public class TeslaRod : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 4;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Chain(p, Kit.Power(p, 4, 1.1f, W5Style.Electric, Affliction.Shock, 2), 12);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.4f, () => Kit.Chain(p, Kit.Power(p, 4, 0.6f, W5Style.Electric), 5));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
