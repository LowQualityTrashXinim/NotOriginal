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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Night: +20% damage; every 6th shot fires an extra homing moon bolt.</summary>
	public class NightjarRifle : W5Gun
	{
		public override void SetDefaults() => Gun(44, 24, AmmoID.Bullet, 13f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item40, 58, 22);

		public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
			if (!Main.dayTime) {
				damage += 0.2f;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (!Main.dayTime) {
				Wave7Player w = player.GetModPlayer<Wave7Player>();
				if (++w.nightShots >= 6) {
					w.nightShots = 0;
					W6Shoot.Bolt(source, position, velocity * 0.8f, damage, knockback, player.whoAmI, 12, 1);
					SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f }, position);
				}
			}
			return true;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.CobaltBar, 12).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<FleshboundSinew>(6).AddIngredient(ItemID.PalladiumBar, 12).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
