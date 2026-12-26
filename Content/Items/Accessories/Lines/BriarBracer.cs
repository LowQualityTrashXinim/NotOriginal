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
	/// <summary>Getting hit strikes the attacker or the nearest enemy for (7 + 150% of your defense) damage.</summary>
	public class BriarBracer : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 1f);
			Kit.Give(p, Stat.Thorns, 0.1f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 1, 1f, W5Style.Leaf));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.IronBar, 6).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.LeadBar, 6).AddTile(TileID.Anvils).Register();
		}
	}
}
