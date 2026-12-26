using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Accessories.Debuffer
{
	/// <summary>+3 to the maximum stacks of every affliction.</summary>
	public class SevenPlaguesMedallion : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 3;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Stacks, 3f);
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.03f * Kit.Different(target);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.DarkShard).AddIngredient(ItemID.SoulofLight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
