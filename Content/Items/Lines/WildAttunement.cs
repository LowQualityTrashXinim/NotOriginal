using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Lines
{
	/// <summary>The Wild Line's Attunement: unlocks and toggles its Resonance perk on every weapon of this mod.</summary>
	public class WildAttunement : AttunementItem
	{
		public override Line Line => Line.Wild;

		protected override int Rarity => ItemRarityID.Cyan;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line, ModContent.ItemType<PenumbralSilk>(), 3).Register();
		}
	}
}
