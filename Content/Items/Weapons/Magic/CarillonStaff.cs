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
	/// <summary>Bells hover where cast (6 s, cap 4). A new bell makes every existing bell ring: a 60% shockwave at each.</summary>
	public class CarillonStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(30, 10, 30, ModContent.ProjectileType<HangingBell>(), 1f, ItemRarityID.Orange, Item.sellPrice(gold: 1, silver: 50), SoundID.Item35);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.type == type) {
					W5.Burst(source, p.Center, 70f, damage * 3 / 5, 3f, player.whoAmI, W5Style.Music, DamageClass.Magic);
					p.localAI[0] = 12;
				}
			}
			R2.Cap(player.whoAmI, type, 4);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class HangingBell : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 360;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 40;
		}

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
			if (Projectile.localAI[0] > 0) {
				Projectile.localAI[0]--;
			}
			Projectile.rotation = (float)Math.Sin(Projectile.localAI[0] * 0.8f) * 0.4f * (Projectile.localAI[0] / 12f);
			Lighting.AddLight(Projectile.Center, 0.4f, 0.25f, 0.1f);
		}
	}
}
