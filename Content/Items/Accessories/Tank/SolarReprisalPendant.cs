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
	/// <summary>Getting hit strikes the attacker or the nearest enemy for (170 + 300% of your defense) damage, inflicting 4 Burn and bursts into 8 fire rays 22 tiles long, dealing (85 + 150% of your defense) damage each (CD: 1s).</summary>
	public class SolarReprisalPendant : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 5;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
			Kit.Give(p, Stat.Thorns, 0.3f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe && Kit.Ready(p, this, 0, 1f)) { Kit.Strike(p, foe, Kit.Thorn(p, 5, 2f, W5Style.Fire, Affliction.Burn, 4)); Kit.Star(p, Kit.Thorn(p, 5, 1f, W5Style.Fire), 8, 22f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FragmentSolar, 10).AddIngredient(ItemID.SoulofMight, 6).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
