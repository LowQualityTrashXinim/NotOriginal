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
	/// <summary>Cord of the Last Martyr, made from the Saint's Cord: everything it does, stronger, and more.</summary>
	public class CordOfTheLastMartyr : SaintsCord
	{
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Life, 50f);
			Kit.Give(p, Stat.Defense, 3f * Kit.Missing(p));
			Kit.Give(p, Stat.Thorns, 0.08f * Kit.Missing(p));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.2f)) Kit.Nova(p, Kit.Thorn(p, 5, 3f, W5Style.Light), 16f);
			if (p.statLife < p.statLifeMax2 / 2 && Kit.Ready(p, this, 1, 9f)) Kit.HealShare(p, 0.2f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SaintsCord>().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
