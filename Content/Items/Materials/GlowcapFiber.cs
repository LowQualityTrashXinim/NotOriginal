using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class GlowcapFiber : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int SellValue => Item.sellPrice(silver: 8);
		protected override Vector3 Light => new Vector3(0.1f, 0.25f, 0.5f);
	}
}
