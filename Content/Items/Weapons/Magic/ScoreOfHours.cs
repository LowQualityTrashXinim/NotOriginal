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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Resonant Line reward. Plays three homing notes in a fan.</summary>
	public class ScoreOfHours : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(56, 10, 20, ModContent.ProjectileType<FOrb>(), 10f, ItemRarityID.LightPurple, Item.sellPrice(gold: 8), SoundID.Item8, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++) {
				W6Shoot.Bolt(source, position, velocity.RotatedBy(0.15f * i), damage, knockback, player.whoAmI, HColor.Petal, 1);
			}
			return false;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Resonant, ModContent.ItemType<CogAlloy>(), 8).Register();
		}
	}
}
