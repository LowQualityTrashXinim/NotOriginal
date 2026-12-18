using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class PenumbralSilk : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Cyan;
		protected override int SellValue => Item.sellPrice(gold: 1);
		protected override Vector3 Light => new Vector3(0.35f, 0.15f, 0.5f);
	}
}
