using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Lines
{
	/// <summary>Pyre Doll, made from the Emberheart Doll: everything it does, stronger, and more.</summary>
	public class PyreDoll : EmberheartDoll
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Reach, 0.15f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 1.8f, () => Kit.Nova(p, Kit.Power(p, 4, 0.7f, W5Style.Fire, Affliction.Burn, 2), 10f));
		}

		public override void OnSlay(Player p, NPC target) {
			Kit.Blast(p, target, Kit.Power(p, 4, 0.7f, W5Style.Fire), 6f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberheartDoll>().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.Cog, 15).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
