using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class RadiantElixir : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<RadiantElixirBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Cyan;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Daybloom, 1).AddIngredient(ModContent.ItemType<RadiantWingscale>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>Kills heal 6 life.</summary>
	public class RadiantElixirBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.OnKillHealing.Flat += 6f;
			p.GetDamage(DamageClass.Generic) += 0.08f;
		}
	}
}
