using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Waiting between swings (up to 2 s) charges the next swing to up to double damage.</summary>
	public class HeartwoodSplitter : W5Sword
	{
		public override void SetDefaults() {
			Sword(18, 28, 6f, ItemRarityID.Blue, Item.sellPrice(silver: 50), 40);
			Item.autoReuse = false;
		}

		public override bool? UseItem(Player player) {
			if (player.ItemAnimationJustStarted) {
				Wave5Player w5 = player.GetModPlayer<Wave5Player>();
				w5.StartSplitterSwing(Item.useAnimation);
				if (w5.splitterCharge >= 1f) {
					SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.6f }, player.Center);
				}
			}
			return null;
		}

		public override void HoldItem(Player player) {
			if (player.itemAnimation == 0 && player.GetModPlayer<Wave5Player>().SplitterReadiness(Item.useAnimation) >= 1f && Main.rand.NextBool(8)) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.WoodFurniture, 0, -1f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= 1f + player.GetModPlayer<Wave5Player>().splitterCharge;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(12).AddRecipeGroup(RecipeGroupID.IronBar, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
