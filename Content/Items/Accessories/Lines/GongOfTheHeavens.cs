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
	/// <summary>Gong of the Heavens, made from the Gong of the Jungle Lord: everything it does, stronger, and more.</summary>
	public class GongOfTheHeavens : GongOfTheJungleLord
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 1, 5f, () => Kit.Nova(p, Kit.Thorn(p, 5, 0.7f, W5Style.Music), 16f));
			if (Kit.Swarmed(p)) Kit.Every(p, this, 2, 5f, () => Kit.Pull(p, 28f) | Kit.Boost(p, Stat.Resist, 0.1f, 3f));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Nova(p, Kit.Thorn(p, 5, 2f, W5Style.Star), 16f, 7f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GongOfTheJungleLord>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
