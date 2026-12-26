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
	/// <summary>Use: summons 3 spore spirits that hunt for 6s, dealing 11 damage, inflicting 2 Toxin.</summary>
	public class PlagueRatWhistle : HeldTool
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 2;
		protected override int Cooldown => 13;

		protected override bool Use(Player p) {
			return Kit.Spirits(p, Kit.Power(p, 2, 0.4f, W5Style.Spore, Affliction.Toxin, 2), 3, 6f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 9f, Affliction.Toxin, 2, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 8).AddIngredient(ItemID.Bone, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
