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
	/// <summary>Bramblelord Bracer, made from the Briarsteel Bracer: everything it does, stronger, and more.</summary>
	public class BramblelordBracer : BriarsteelBracer
	{
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 3f);
			Kit.Give(p, Stat.Thorns, 0.2f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 3, 1.5f, W5Style.Leaf, Affliction.Bleed, 3));
			if (Kit.Ready(p, this, 0, 2f)) Kit.Ring(p, Kit.Thorn(p, 3, 0.5f, W5Style.Leaf), 8);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BriarsteelBracer>().AddIngredient(ItemID.SoulofLight, 8).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
