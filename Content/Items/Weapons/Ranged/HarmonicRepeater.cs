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
	/// <summary>Resonant Line reward. Every 4th shot also fires a piercing sound beam for 75% damage.</summary>
	public class HarmonicRepeater : W5Gun
	{
		int shots;

		public override void SetDefaults() => Gun(50, 8, AmmoID.Bullet, 12f, ItemRarityID.LightPurple, Item.sellPrice(gold: 8), SoundID.Item11, 54, 22);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			shots++;
			Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
			if (shots % 4 == 0) {
				W5.Beam(source, position, position + aim * 640f, damage * 3 / 4, player.whoAmI, W5Style.Music, DamageClass.Ranged);
			}
			return true;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Resonant, ModContent.ItemType<CogAlloy>(), 8).Register();
		}
	}
}
