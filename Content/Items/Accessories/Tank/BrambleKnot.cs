using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Tank
{
	/// <summary>Getting hit strikes the attacker or the nearest enemy for (5 + 120% of your defense) damage and roots non-boss enemies within 5 tiles for 1s (CD: 5s).</summary>
	public class BrambleKnot : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 1;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe && Kit.Ready(p, this, 0, 5f)) { Kit.Strike(p, foe, Kit.Thorn(p, 1, 0.8f, W5Style.Leaf)); Kit.Root(p, 5f, 1f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddIngredient(ItemID.Cactus, 20).AddTile(TileID.Anvils).Register();
		}
	}
}
