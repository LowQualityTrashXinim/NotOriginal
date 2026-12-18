using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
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
}
