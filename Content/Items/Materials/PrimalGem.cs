using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.EchoWell;

namespace NotOriginal.Content.Items.Materials
{
	/// <summary>Buys one pull from the Echo Well. Every boss drops 1 to 3. Can't be sold or crafted.</summary>
	public class PrimalGem : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.ItemNoGravity[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 24;
			Item.height = 26;
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.Cyan;
			Item.value = 0;
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.7f);

		public override void PostUpdate() => Lighting.AddLight(Item.Center, 0.25f, 0.5f, 0.5f);

		public override bool CanRightClick() => true;
		public override bool ConsumeItem(Player player) => false;
		public override void RightClick(Player player) => EchoWellSystem.Toggle();
	}
}
