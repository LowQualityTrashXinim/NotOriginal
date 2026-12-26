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
	/// <summary>Bracer of the World Bramble, made from the Thornheart Bracer: everything it does, stronger, and more.</summary>
	public class BracerOfTheWorldBramble : ThornheartBracer
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 7f);
			Kit.Give(p, Stat.Thorns, 0.45f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 5, 2.2f, W5Style.Leaf, Affliction.Bleed, 5));
			if (Kit.Ready(p, this, 0, 2f)) Kit.Ring(p, Kit.Thorn(p, 5, 0.5f, W5Style.Leaf), 14);
			if (Kit.Ready(p, this, 1, 5f)) Kit.Root(p, 12f, 2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ThornheartBracer>().AddIngredient(ItemID.FragmentStardust, 10).AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
