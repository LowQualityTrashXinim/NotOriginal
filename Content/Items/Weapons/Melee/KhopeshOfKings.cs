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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings summon spectral khopeshes that circle you (up to three). Right-click hurls them all at the cursor.</summary>
	public class KhopeshOfKings : W5Sword
	{
		public override void SetDefaults() {
			Sword(115, 22, 5f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), 48);
			Item.shoot = ModContent.ProjectileType<RoyalKhopesh>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			Item.useStyle = player.altFunctionUse == 2 ? ItemUseStyleID.Shoot : ItemUseStyleID.Swing;
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int orbiting = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[1] == 0) {
					orbiting++;
					if (player.altFunctionUse == 2) {
						p.ai[1] = 1;
						p.velocity = (Main.MouseWorld - p.Center).SafeNormalize(Vector2.UnitX) * 20f;
						p.netUpdate = true;
					}
				}
			}
			if (player.altFunctionUse == 2) {
				if (orbiting > 0) {
					SoundEngine.PlaySound(SoundID.Item71, player.Center);
				}
				return false;
			}
			if (orbiting < 3) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, (int)(damage * 0.7f), knockback, player.whoAmI, orbiting * MathHelper.TwoPi / 3f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>
	/// Khopesh of Kings: a spectral khopesh that circles you while you hold the weapon (up to three).
	/// ai[0] = start angle, ai[1] = 0 orbiting / 1 hurled at the cursor.
	/// </summary>
	public class RoyalKhopesh : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.4f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
			if (Projectile.ai[1] == 0) {
				if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<KhopeshOfKings>()) {
					Projectile.Kill();
					return;
				}
				Projectile.timeLeft = 600;
				float a = Projectile.ai[0] + Main.GlobalTimeWrappedHourly * 4f;
				Projectile.Center = owner.MountedCenter + a.ToRotationVector2() * 72f;
				Projectile.velocity = Vector2.Zero;
				return;
			}
			if (Projectile.timeLeft > 90) {
				Projectile.timeLeft = 90;
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Midas, 300);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 230, 150, 180), Projectile.ai[1] == 1 ? 0.6f : 0.3f, 0.04f);
			return false;
		}
	}

	/// <summary>KhopeshOfKings's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class KhopeshOfKingsSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<KhopeshOfKings>();

		protected override Color BackColor => new Color(130, 90, 20);
		protected override Color MiddleColor => new Color(245, 200, 70);
		protected override Color FrontColor => new Color(255, 245, 180);
		protected override int MaxHits => 5;
	}
}
