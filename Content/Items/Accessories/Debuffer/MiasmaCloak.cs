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
	/// <summary>Every 1.5s, inflicts 2 Toxin on every enemy within 9 tiles.</summary>
	public class MiasmaCloak : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f * Math.Min(8, Kit.Afflicted(p, 40f)));
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.5f, () => Kit.Miasma(p, 9f, Affliction.Toxin, 2, 3));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.SoulofNight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
