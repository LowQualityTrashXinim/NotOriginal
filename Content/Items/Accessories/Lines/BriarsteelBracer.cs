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
	/// <summary>Briarsteel Bracer, made from the Briar Bracer: everything it does, stronger, and more.</summary>
	public class BriarsteelBracer : BriarBracer
	{
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
			Kit.Give(p, Stat.Thorns, 0.15f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 2, 1.2f, W5Style.Leaf, Affliction.Bleed, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BriarBracer>().AddIngredient(ItemID.Stinger, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
