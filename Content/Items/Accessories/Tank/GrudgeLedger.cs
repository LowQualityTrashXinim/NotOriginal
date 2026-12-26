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
	/// <summary>Getting hit strikes the attacker or the nearest enemy for (16 + 180% of your defense) damage and inflicts 2 Rot on the attacker or the nearest enemy.</summary>
	public class GrudgeLedger : StyleAccessory
	{
		protected override Playstyle Style => Playstyle.Tank;
		protected override int Tier => 2;

		protected override void Update(Player p) {
			Kit.Give(p, Stat.Defense, 2f);
		}

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Kit.Attacker(m.DamageSource) is NPC n && Kit.Stacks(n) > 0) m.FinalDamage *= 0.95f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (Kit.Foe(p, info.DamageSource) is NPC foe) { Kit.Strike(p, foe, Kit.Thorn(p, 2, 1.2f, W5Style.Ink)); Kit.Afflict(p, foe, Affliction.Rot, 2, 2); }
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ShadowScale, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.TissueSample, 8).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}
}
