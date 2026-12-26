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
	/// <summary>Pipe of the Pumpkin Moon, made from the Pipe of Cursed Smoke: everything it does, stronger, and more.</summary>
	public class PipeOfThePumpkinMoon : PipeOfCursedSmoke
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Lasting, 0.18f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 2f, () => Kit.Miasma(p, 13f, Affliction.Burn, 3, 4));
			Kit.Every(p, this, 1, 4f, () => Kit.React(p, Affliction.Burn, Affliction.Toxin, Kit.Power(p, 4, 1.2f, W5Style.Fire), 7f));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PipeOfCursedSmoke>().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
