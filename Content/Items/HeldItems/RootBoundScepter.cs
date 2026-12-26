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
	/// <summary>Use: roots non-boss enemies within 18 tiles for 3s and releases a leaf blast around you, dealing (26 + 150% of your defense) damage within 18 tiles, inflicting 3 Toxin.</summary>
	public class RootBoundScepter : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Cooldown => 13;

		protected override bool Use(Player p) {
			return Kit.Root(p, 18f, 3f) | Kit.Nova(p, Kit.Thorn(p, 3, 1f, W5Style.Leaf, Affliction.Toxin, 3), 18f);
		}

		public override void UpdateHeld(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
			Kit.Give(p, Stat.Regen, 2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
