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
	/// <summary>Use: fires 14 bone bolts in every direction, dealing (14 + 150% of your defense) damage each, inflicting 2 Bleed.</summary>
	public class BoneTotem : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Ring(p, Kit.Thorn(p, 2, 1f, W5Style.Bone, Affliction.Bleed, 2), 14);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1f)) Kit.Ring(p, Kit.Thorn(p, 2, 0.6f, W5Style.Bone), 6);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
