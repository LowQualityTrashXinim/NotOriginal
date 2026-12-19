using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Lines
{
	/// <summary>The Recorded Line's Attunement: unlocks and toggles its Resonance perk on every weapon of this mod.</summary>
	public class RecordedAttunement : AttunementItem
	{
		public override Line Line => Line.Recorded;

		protected override int Rarity => ItemRarityID.Red;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line, ModContent.ItemType<StarchartVellum>(), 3).Register();
		}
	}
}
