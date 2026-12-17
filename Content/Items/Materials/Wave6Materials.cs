using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	// Wave 6 boss materials, in progression order.
	public class Loamhide : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int SellValue => Item.sellPrice(silver: 5);
	}

	public class WispWax : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int SellValue => Item.sellPrice(silver: 10);
		protected override Vector3 Light => new Vector3(0.15f, 0.45f, 0.35f);
	}

	public class Thornhide : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int SellValue => Item.sellPrice(silver: 15);
	}

	public class ValorShard : BossMaterial
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int SellValue => Item.sellPrice(silver: 30);
		protected override Vector3 Light => new Vector3(0.35f, 0.4f, 0.5f);
	}

	public class CogAlloy : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int SellValue => Item.sellPrice(silver: 40);
	}

	public class BloomCore : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int SellValue => Item.sellPrice(silver: 60);
		protected override Vector3 Light => new Vector3(0.5f, 0.25f, 0.4f);
	}

	public class PharaohsGilt : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int SellValue => Item.sellPrice(silver: 75);
		protected override Vector3 Light => new Vector3(0.5f, 0.4f, 0.15f);
	}

	public class PenumbralSilk : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Cyan;
		protected override int SellValue => Item.sellPrice(gold: 1);
		protected override Vector3 Light => new Vector3(0.35f, 0.15f, 0.5f);
	}

	public class StarchartVellum : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int SellValue => Item.sellPrice(gold: 1, silver: 50);
		protected override Vector3 Light => new Vector3(0.3f, 0.45f, 0.6f);
	}

	public class Godspark : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Purple;
		protected override int SellValue => Item.sellPrice(gold: 4);
		protected override Vector3 Light => new Vector3(0.7f, 0.65f, 0.5f);
	}
}
