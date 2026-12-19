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
	/// <summary>Wild Line reward. Hits burst into a spore cloud for a third of the hit.</summary>
	public class MothwingScythe : W5Sword
	{
		uint lastEffect;

		public override void SetDefaults() => Sword(150, 22, 6f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), 58);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.GameUpdateCount - lastEffect < 15) {
				return;
			}
			lastEffect = Main.GameUpdateCount;
			IEntitySource src = player.GetSource_ItemUse(Item);
			W5.Burst(src, target.Center, 80f, damageDone / 3, 1f, player.whoAmI, W5Style.Spore, DamageClass.Melee, target.whoAmI);
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Wild, ModContent.ItemType<PenumbralSilk>(), 8).Register();
		}
	}

	public class MothwingScytheSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<MothwingScythe>();

		protected override Color BackColor => new Color(30, 60, 40);
		protected override Color MiddleColor => new Color(140, 230, 120);
		protected override Color FrontColor => new Color(220, 255, 200);
		protected override float ScaleMulti => 0.8f;
	}
}
