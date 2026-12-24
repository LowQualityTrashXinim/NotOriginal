using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class EchoDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<EchoDraughtBuff>();
		protected override int Minutes => 8;
		protected override int Rarity => ItemRarityID.LightRed;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Moonglow, 1).AddIngredient(ModContent.ItemType<EchoCrystal>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+30% invincibility time after being hit.</summary>
	public class EchoDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			s.Iframe += 0.3f;
		}
	}
}
