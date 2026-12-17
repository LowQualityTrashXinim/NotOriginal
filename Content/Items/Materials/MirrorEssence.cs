using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Items.Materials
{
	public class MirrorEssence : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 25;
			ItemID.Sets.ItemNoGravity[Type] = true;
			ItemID.Sets.ItemIconPulse[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Red;
			Item.material = true;
		}

		public override void PostUpdate() {
			Lighting.AddLight(Item.Center, new Vector3(0.6f, 0.65f, 0.8f));
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
