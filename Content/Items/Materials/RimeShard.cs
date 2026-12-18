using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class RimeShard : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int SellValue => Item.sellPrice(silver: 45);
		protected override Vector3 Light => new Vector3(0.2f, 0.35f, 0.45f);
	}
}
