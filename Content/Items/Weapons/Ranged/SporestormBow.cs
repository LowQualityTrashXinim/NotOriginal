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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Wild Line reward. Every shot also looses two homing seeds for 35% damage each.</summary>
	public class SporestormBow : W5Gun
	{
		int shots;

		public override void SetDefaults() => Gun(120, 20, AmmoID.Arrow, 13f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item5, 26, 58);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			shots++;
			Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
			for (int i = -1; i <= 1; i += 2) {
				W6Shoot.Bolt(source, position, velocity.RotatedBy(0.2f * i) * 0.8f, damage * 7 / 20, knockback, player.whoAmI, HColor.Leaf, 1);
			}
			return true;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Wild, ModContent.ItemType<PenumbralSilk>(), 8).Register();
		}
	}
}
