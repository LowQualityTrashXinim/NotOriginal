using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Potions.Styles
{
	public class CocktailOfSevenIlls : StylePotion
	{
		protected override Playstyle Style => Playstyle.Debuffer;
		protected override int Tier => 5;
		protected override int Buff => ModContent.BuffType<CocktailOfSevenIllsBuff>();
		protected override int Minutes => 8;

		public override void AddRecipes() {
			CreateRecipe(4).AddIngredient(ItemID.BottledWater, 4).AddIngredient(ItemID.Moonglow).AddIngredient(ItemID.FragmentVortex).AddIngredient(ItemID.Deathweed).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Every 4th weapon hit inflicts 2 Bleed, 2 Burn, 2 Toxin and 2 Frost.</summary>
	public class CocktailOfSevenIllsBuff : StylePotionBuff
	{
		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			m.SourceDamage += 0.03f * Kit.Different(target);
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (Kit.Nth(p, this, 0, 4)) { Kit.Afflict(p, target, Affliction.Bleed, 2, 5); Kit.Afflict(p, target, Affliction.Burn, 2, 5); Kit.Afflict(p, target, Affliction.Toxin, 2, 5); Kit.Afflict(p, target, Affliction.Frost, 2, 5); }
		}
	}
}
