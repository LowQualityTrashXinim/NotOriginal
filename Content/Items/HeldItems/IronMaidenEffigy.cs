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
	/// <summary>Use: bursts into 10 steel rays 14 tiles long, dealing (19 + 210% of your defense) damage each, inflicting 3 Bleed.</summary>
	public class IronMaidenEffigy : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;
		protected override int Cooldown => 14;

		protected override bool Use(Player p) {
			return Kit.Star(p, Kit.Thorn(p, 2, 1.4f, W5Style.Steel, Affliction.Bleed, 3), 10, 14f);
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) Kit.Strike(p, foe, Kit.Thorn(p, 2, 1.5f, W5Style.Steel, Affliction.Bleed, 2));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DemoniteBar, 8).AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.CrimtaneBar, 8).AddIngredient(ItemID.HellstoneBar, 8).AddIngredient(ItemID.BeeWax, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
