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
	/// <summary>Spin-up: use time drops from 20 to 5 over 3 s of firing; 6 s of non-stop fire overheats it for 2 s.</summary>
	public class GatlingCrank : W5Gun
	{
		public override void SetDefaults() => Gun(26, 20, AmmoID.Bullet, 11f, ItemRarityID.LightPurple, Item.sellPrice(gold: 4), SoundID.Item11, 56, 24);

		public override float UseTimeMultiplier(Player player) => 1f - 0.75f * Math.Min(1f, player.GetModPlayer<Wave7Player>().spin / 180f);

		public override float UseAnimationMultiplier(Player player) => UseTimeMultiplier(player);

		public override bool CanUseItem(Player player) => player.GetModPlayer<Wave7Player>().overheat <= 0;

		public override void HoldItem(Player player) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			if (player.itemAnimation > 0) {
				w.spin++;
				w.spinIdle = 20;
				if (w.spin > 360) {
					w.spin = 0;
					w.overheat = 120;
					SoundEngine.PlaySound(SoundID.Item34 with { Pitch = -0.5f }, player.Center);
				}
			}
			if (w.overheat > 0 && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(player.itemLocation, 10, 10, DustID.Smoke, 0, -2f, 100, default, 1.2f);
			}
			else if (w.spin > 240 && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(player.itemLocation, 10, 10, DustID.Torch, 0, -1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.06f), type, damage, knockback, player.whoAmI);
			return false;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => !Main.rand.NextBool(3);

		public override Vector2? HoldoutOffset() => new Vector2(-10f, 2f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MythrilBar, 14).AddIngredient(ItemID.IllegalGunParts).AddTile(TileID.MythrilAnvil).Register();
			CreateRecipe().AddIngredient(ItemID.OrichalcumBar, 14).AddIngredient(ItemID.IllegalGunParts).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
