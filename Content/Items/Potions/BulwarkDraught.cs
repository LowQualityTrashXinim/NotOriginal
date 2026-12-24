using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Potions
{
	public class BulwarkDraught : CombatPotion
	{
		protected override int Buff => ModContent.BuffType<BulwarkDraughtBuff>();
		protected override int Minutes => 6;
		protected override int Rarity => ItemRarityID.Green;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.BottledWater).AddIngredient(ItemID.Shiverthorn, 1).AddIngredient(ModContent.ItemType<Loamhide>(), 1).AddTile(TileID.Bottles).Register();
		}
	}

	/// <summary>+30 barrier (soaks damage before your life, refills when you avoid hits).</summary>
	public class BulwarkDraughtBuff : CombatPotionBuff
	{
		protected override void Apply(Player p, PlayerStatsHandle s, CombatPotionPlayer pp) {
			p.GetModPlayer<AegisPlayer>().barrierMax += 30f;
		}
	}
}
