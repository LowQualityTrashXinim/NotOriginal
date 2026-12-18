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
	/// <summary>Slow verse to the cursor; pulses three light rings (100%) 20 ticks apart, then detonates (300%).</summary>
	public class Amen : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(300, 25, 30, ModContent.ProjectileType<AmenVerse>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 40), SoundID.Item29, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, (Main.MouseWorld - position) / 80f, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(10).AddIngredient(ItemID.LunarBar, 5).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class AmenVerse : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 80;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.7f);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (Projectile.timeLeft is 60 or 40 or 20) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 140f, Projectile.damage, 4f, Projectile.owner, W5Style.Light, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.6f }, Projectile.Center);
			}
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item122, Projectile.Center);
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 200f, Projectile.damage * 3, 8f, Projectile.owner, W5Style.Light, DamageClass.Magic);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 245, 210), 2f);
			return false;
		}
	}
}
