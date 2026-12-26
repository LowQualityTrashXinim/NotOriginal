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
	/// <summary>Poltergeist Cage, made from the Will-o'-Wisp Cage: everything it does, stronger, and more.</summary>
	public class PoltergeistCage : WillOWispCage
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Speed, 0.08f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4.5f, () => Kit.Spirits(p, Kit.Power(p, 4, 0.6f, W5Style.Lunar, Affliction.Hex, 1), 3, 5f));
		}

		public override void OnSlay(Player p, NPC target) {
			if (Kit.Nth(p, this, 1, 6)) Kit.Ring(p, Kit.Power(p, 4, 0.7f, W5Style.Lunar), 10);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WillOWispCage>().AddIngredient(ItemID.Ectoplasm, 8).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
