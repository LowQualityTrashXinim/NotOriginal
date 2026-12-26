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
	/// <summary>Bonebound Ward, made from the Oaken Ward: everything it does, stronger, and more.</summary>
	public class BoneboundWard : OakenWard
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
		}

		public override bool Dodge(Player p, Player.HurtInfo info) {
			if (Kit.Block(p, 26f)) { if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 2, 1.5f, W5Style.Steel)); return true; }
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OakenWard>().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<OakenWard>().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.Obsidian, 15).AddTile(TileID.Anvils).Register();
		}
	}
}
