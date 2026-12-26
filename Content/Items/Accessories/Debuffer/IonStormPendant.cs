using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>Every 2s, sends a lightning beam through up to 6 enemies, dealing 36 damage each, inflicting 2 Shock.</summary>
	public class IonStormPendant : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Potency, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Chain(p, Kit.Power(p, 4, 0.4f, W5Style.Electric, Affliction.Shock, 2), 6));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
