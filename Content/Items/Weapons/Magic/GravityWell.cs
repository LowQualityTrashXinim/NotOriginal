using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class GravityWell : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(140, 30, 40, ModContent.ProjectileType<BlackHole>(), 1f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item117);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			Vector2 spot = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref spot);
			Projectile.NewProjectile(source, spot, Vector2.Zero, type, damage / 3, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentNebula, 12).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Gravity Well: a black hole that pulls in non-boss enemies and crushes everything inside.</summary>
	public class BlackHole : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 80;
			Projectile.height = 80;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Projectile.rotation -= 0.15f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 240 - Projectile.timeLeft) / 15f);
			W5Pull.PullNonBosses(Projectile.Center, 320f, 3.5f);
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(200f, 200f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.PurpleTorch, -off * 0.05f, 100, default, 1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}
}
