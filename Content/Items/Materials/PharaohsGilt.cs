using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class PharaohsGilt : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int SellValue => Item.sellPrice(silver: 75);
		protected override Vector3 Light => new Vector3(0.5f, 0.4f, 0.15f);
	}
}
