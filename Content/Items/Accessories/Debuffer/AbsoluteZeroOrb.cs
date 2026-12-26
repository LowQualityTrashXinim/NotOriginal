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
	/// <summary>Every 3s, inflicts 3 Frost on every enemy within 14 tiles.</summary>
	public class AbsoluteZeroOrb : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 4;

		public override void Late(Player p) {
			Kit.Every(p, this, 0, 3f, () => Kit.Miasma(p, 14f, Affliction.Frost, 3, 4));
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Stacks(target) >= 20 && Kit.Ready(p, this, 1, 4f)) Kit.Blast(p, target, Kit.Power(p, 4, 1.8f, W5Style.Ice), 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.SoulofSight, 6).AddIngredient(ItemID.Ectoplasm, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
