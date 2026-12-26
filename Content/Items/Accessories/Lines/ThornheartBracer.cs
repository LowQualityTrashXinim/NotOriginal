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
	/// <summary>Thornheart Bracer, made from the Bramblelord Bracer: everything it does, stronger, and more.</summary>
	public class ThornheartBracer : BramblelordBracer
	{
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Thorns, 0.3f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 4, 1.8f, W5Style.Leaf, Affliction.Bleed, 4));
			if (Kit.Ready(p, this, 0, 2f)) Kit.Ring(p, Kit.Thorn(p, 4, 0.5f, W5Style.Leaf), 10);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BramblelordBracer>().AddIngredient(ItemID.ChlorophyteBar, 8).AddIngredient(ItemID.TurtleShell).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
