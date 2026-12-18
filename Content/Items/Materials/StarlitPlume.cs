using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class StarlitPlume : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int SellValue => Item.sellPrice(silver: 80);
		protected override Vector3 Light => new Vector3(0.45f, 0.4f, 0.2f);
	}
}
