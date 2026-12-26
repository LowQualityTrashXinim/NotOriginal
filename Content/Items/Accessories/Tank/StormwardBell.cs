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
	/// <summary>x0.88 projectile damage taken.</summary>
	public class StormwardBell : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 4f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.FromShot(m.DamageSource)) m.FinalDamage *= 0.88f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Ready(p, this, 0, 1.5f)) Kit.Chain(p, Kit.Thorn(p, 3, 0.9f, W5Style.Electric, Affliction.Shock, 1), 4);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofFlight, 10).AddIngredient(ItemID.UnicornHorn).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
