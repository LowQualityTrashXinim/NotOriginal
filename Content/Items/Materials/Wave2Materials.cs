using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	public abstract class BossMaterial : ModItem
	{
		protected abstract int Rarity { get; }
		protected abstract int SellValue { get; }
		protected virtual Vector3 Light => Vector3.Zero;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = SellValue;
			Item.rare = Rarity;
			Item.material = true;
		}

		public override void PostUpdate() {
			if (Light != Vector3.Zero) {
				Lighting.AddLight(Item.Center, Light);
			}
		}
	}

	public class GlowcapFiber : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Green;
		protected override int SellValue => Item.sellPrice(silver: 8);
		protected override Vector3 Light => new Vector3(0.1f, 0.25f, 0.5f);
	}

	public class SirenScale : BossMaterial
	{
		protected override int Rarity => ItemRarityID.LightRed;
		protected override int SellValue => Item.sellPrice(silver: 30);
		protected override Vector3 Light => new Vector3(0.1f, 0.3f, 0.35f);
	}

	public class ArchiveFragment : BossMaterial
	{
		protected override int Rarity => ItemRarityID.Yellow;
		protected override int SellValue => Item.sellPrice(silver: 60);
		protected override Vector3 Light => new Vector3(0.35f, 0.3f, 0.15f);
	}
}
