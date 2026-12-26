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
	/// <summary>Getting hit strikes the attacker or the nearest enemy for (31 + 180% of your defense) damage, inflicting 3 Bleed and fires 8 steel bolts in every direction, dealing (13 + 75% of your defense) damage each (CD: 1s).</summary>
	public class PorcupinePlate : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 5f);
			Kit.Give(p, Stat.Thorns, 0.15f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe && Kit.Ready(p, this, 0, 1f)) { Kit.Strike(p, foe, Kit.Thorn(p, 3, 1.2f, W5Style.Steel, Affliction.Bleed, 3)); Kit.Ring(p, Kit.Thorn(p, 3, 0.5f, W5Style.Steel), 8); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.CobaltBar, 10).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.TitaniumBar, 8).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.PalladiumBar, 10).AddIngredient(ItemID.AdamantiteBar, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
