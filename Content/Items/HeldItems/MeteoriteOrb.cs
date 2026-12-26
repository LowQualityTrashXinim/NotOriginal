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
	/// <summary>Use: drops 6 fire beams from the sky on random enemies, dealing 33 damage each.</summary>
	public class MeteoriteOrb : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 2;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Skyfall(p, Kit.Power(p, 2, 1.2f, W5Style.Fire), 6);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Orbit(p, Kit.Power(p, 2, 0.7f, W5Style.Fire), 2, 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.Wire, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
