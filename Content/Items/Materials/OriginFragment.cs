using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Materials
{
	public class OriginFragment : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int SellValue => Item.sellPrice(gold: 2);
		protected override Vector3 Light => new Vector3(0.5f, 0.5f, 0.5f);
	}
}
