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
	/// <summary>x0.85 projectile damage taken.</summary>
	public class LeviathanScute : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 4;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 7f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.FromShot(m.DamageSource)) m.FinalDamage *= 0.85f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Suffered(p, this, 0, info.Damage, 0.2f)) { Kit.Nova(p, Kit.Thorn(p, 4, 2f, W5Style.Water), 16f, 9f); Kit.HealShare(p, 0.05f); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.TurtleShell).AddIngredient(ItemID.ShroomiteBar, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
