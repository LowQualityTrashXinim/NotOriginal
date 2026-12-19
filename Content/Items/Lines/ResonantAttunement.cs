using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Lines
{
	/// <summary>The Resonant Line's Attunement: unlocks and toggles its Resonance perk on every weapon of this mod.</summary>
	public class ResonantAttunement : AttunementItem
	{
		public override Line Line => Line.Resonant;

		protected override int Rarity => ItemRarityID.Lime;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line, ModContent.ItemType<CogAlloy>(), 3).Register();
		}
	}
}
