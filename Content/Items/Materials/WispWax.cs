using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class WispWax : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int SellValue => Item.sellPrice(silver: 10);
		protected override Vector3 Light => new Vector3(0.15f, 0.45f, 0.35f);
	}
}
