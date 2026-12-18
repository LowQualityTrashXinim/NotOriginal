using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class PrismShard : BossMaterial
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int SellValue => Item.sellPrice(silver: 35);
		protected override Vector3 Light => new Vector3(0.4f, 0.35f, 0.45f);
	}
}
