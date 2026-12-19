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
	/// <summary>Recorded Line reward. Casts an ink orb that blinks behind the nearest enemy and splits into three shards.</summary>
	public class LastEdition : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(160, 14, 22, ModContent.ProjectileType<FOrb>(), 9f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item8, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			W6Shoot.Bolt(source, position, velocity, damage, knockback, player.whoAmI, HColor.Ink, 6, 3);
			return false;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Recorded, ModContent.ItemType<StarchartVellum>(), 8).Register();
		}
	}
}
