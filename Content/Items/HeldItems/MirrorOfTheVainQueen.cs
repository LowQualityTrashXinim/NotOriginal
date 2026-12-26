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
	/// <summary>Use: leaves a dome of 10 tiles for 4s that destroys enemy projectiles and fires 16 light bolts in every direction, dealing (26 + 150% of your defense) damage each.</summary>
	public class MirrorOfTheVainQueen : HeldTool
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 3;
		protected override int Cooldown => 16;

		protected override bool Use(Player p) {
			return Kit.Ward(p, 10f, 4f) | Kit.Ring(p, Kit.Thorn(p, 3, 1f, W5Style.Light), 16);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.FromShot(m.DamageSource)) m.FinalDamage *= 0.8f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CrystalShard, 15).AddIngredient(ItemID.SoulofNight, 6).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
