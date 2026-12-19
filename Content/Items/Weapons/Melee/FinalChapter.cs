using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Recorded Line reward. Hits tear out three ink shards that seek other enemies.</summary>
	public class FinalChapter : W5Sword
	{
		uint lastEffect;

		public override void SetDefaults() => Sword(175, 20, 6.5f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.GameUpdateCount - lastEffect < 15) {
				return;
			}
			lastEffect = Main.GameUpdateCount;
			IEntitySource src = player.GetSource_ItemUse(Item);
			for (int i = 0; i < 3; i++) {
				W6Shoot.Bolt(src, target.Center, Main.rand.NextVector2CircularEdge(8f, 8f), damageDone / 4, 1f, player.whoAmI, HColor.Ink, 1, 0, true);
			}
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Recorded, ModContent.ItemType<StarchartVellum>(), 8).Register();
		}
	}

	public class FinalChapterSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<FinalChapter>();

		protected override Color BackColor => new Color(40, 20, 70);
		protected override Color MiddleColor => new Color(130, 90, 200);
		protected override Color FrontColor => new Color(220, 200, 255);
		protected override float ScaleMulti => 0.8f;
	}
}
