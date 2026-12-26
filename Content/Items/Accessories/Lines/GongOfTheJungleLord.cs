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
	/// <summary>Gong of the Jungle Lord, made from the Gong of Crystal: everything it does, stronger, and more.</summary>
	public class GongOfTheJungleLord : GongOfCrystal
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 6f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 1, 5f, () => Kit.Nova(p, Kit.Thorn(p, 4, 0.7f, W5Style.Music), 12f));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 4, 1.5f, W5Style.Spore), 12f, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GongOfCrystal>().AddIngredient(ItemID.ShroomiteBar, 8).AddIngredient(ItemID.BeetleHusk, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
