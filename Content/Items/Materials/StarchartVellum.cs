using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class StarchartVellum : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int SellValue => Item.sellPrice(gold: 1, silver: 50);
		protected override Vector3 Light => new Vector3(0.3f, 0.45f, 0.6f);
	}
}
