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
	/// <summary>Use: inflicts 4 Toxin and 3 Burn on every enemy within 14 tiles.</summary>
	public class AlembicOfContagion : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Miasma(p, 14f, Affliction.Toxin, 4, 3) | Kit.Miasma(p, 14f, Affliction.Burn, 3, 3);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.React(p, Affliction.Toxin, Affliction.Burn, Kit.Power(p, 3, 1.2f, W5Style.Fire), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LivingFireBlock, 15).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
