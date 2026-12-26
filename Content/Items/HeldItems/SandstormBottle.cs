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
	/// <summary>Use: sends a sand tornado at the nearest enemy that drags enemies along, dealing 41 damage 4 times per second for 3s and fires 10 sand bolts in every direction, dealing 36 damage each.</summary>
	public class SandstormBottle : HeldTool
	{
		protected override Playstyle Style => Playstyle.LivingWeapon;
		protected override int Tier => 3;
		protected override int Cooldown => 12;

		protected override bool Use(Player p) {
			return Kit.Twister(p, Kit.Power(p, 3, 0.8f, W5Style.Sand)) | Kit.Ring(p, Kit.Power(p, 3, 0.7f, W5Style.Sand), 10);
		}

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 4f, () => Kit.Twister(p, Kit.Power(p, 3, 0.5f, W5Style.Sand)));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.AncientBattleArmorMaterial).AddIngredient(ItemID.CrystalShard, 8).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
