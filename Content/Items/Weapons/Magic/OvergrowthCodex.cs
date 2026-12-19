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
	/// <summary>Wild Line reward. Lobs a heavy seed that bursts into four homing shards.</summary>
	public class OvergrowthCodex : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(140, 12, 24, ModContent.ProjectileType<FOrb>(), 8f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item8, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Leaf, 2, 4);
			return false;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Wild, ModContent.ItemType<PenumbralSilk>(), 8).Register();
		}
	}
}
