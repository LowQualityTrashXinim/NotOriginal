using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class BloomCore : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int SellValue => Item.sellPrice(silver: 60);
		protected override Vector3 Light => new Vector3(0.5f, 0.25f, 0.4f);
	}
}
