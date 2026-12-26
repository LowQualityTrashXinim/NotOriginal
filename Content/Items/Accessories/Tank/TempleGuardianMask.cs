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
	/// <summary>A single hit can't take more than 40% of your max life.</summary>
	public class TempleGuardianMask : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 8f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			m.ModifyHurtInfo += (ref Player.HurtInfo h) => h.Damage = Math.Min(h.Damage, (int)(p.statLifeMax2 * 0.4f));
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 2f)) Kit.Star(p, Kit.Thorn(p, 4, 0.9f, W5Style.Fire), 6, 18f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFright, 6).AddIngredient(ItemID.HallowedBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
