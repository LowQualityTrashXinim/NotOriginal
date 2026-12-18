using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	public abstract class ModPotion : ModItem
	{
		protected abstract int Buff { get; }
		protected abstract int Minutes { get; }
		protected abstract Color[] DrinkColors { get; }
		protected virtual int Rarity => ItemRarityID.Blue;

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 20;
			ItemID.Sets.DrinkParticleColors[Type] = DrinkColors;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.DrinkLiquid;
			Item.useAnimation = 15;
			Item.useTime = 15;
			Item.useTurn = true;
			Item.UseSound = SoundID.Item3;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(silver: 4);
			Item.buffType = Buff;
			Item.buffTime = Minutes * 60 * 60;
		}
	}
}
