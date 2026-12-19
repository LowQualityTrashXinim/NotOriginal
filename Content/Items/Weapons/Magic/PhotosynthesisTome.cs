using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Leaf bolts; damage scales with the light level at the player (70% to 140%).</summary>
	public class PhotosynthesisTome : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(70, 8, 16, ProjectileID.Leaf, 11f, ItemRarityID.Lime, Item.sellPrice(gold: 6), SoundID.Item8, false);

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			Point t = player.Center.ToTileCoordinates();
			float light = Math.Clamp(Lighting.Brightness(t.X, t.Y), 0f, 1f);
			damage *= MathHelper.Lerp(0.7f, 1.4f, light);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = -1; i <= 1; i++) {
				Projectile p = Projectile.NewProjectileDirect(source, position, velocity.RotatedBy(i * 0.12f), type, damage, knockback, player.whoAmI);
				p.DamageType = DamageClass.Magic;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BulbPetal>(6).AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}
}
