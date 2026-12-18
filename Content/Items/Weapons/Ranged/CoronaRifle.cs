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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Firing heats the rifle. Hot rounds (above 70% heat) are solar flares that burn in a ring on hit.
	/// At full heat it overheats: a nova bursts around you and the rifle locks for a second and a half.
	/// </summary>
	public class CoronaRifle : W5Gun
	{
		public override void SetDefaults() => Gun(145, 16, AmmoID.Bullet, 14f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), SoundID.Item40, 62, 26);

		public override bool CanUseItem(Player player) => player.GetModPlayer<Wave6WeaponPlayer>().coronaLock <= 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			bool hot = w.coronaHeat >= 70f;
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<CoronaBullet>(), hot ? (int)(damage * 1.25f) : damage, knockback, player.whoAmI, hot ? 1 : 0);
			w.coronaHeat += 9f;
			if (w.coronaHeat >= 100f) {
				w.coronaHeat = 100f;
				w.coronaLock = 90;
				W5.Burst(source, player.Center, 160f, damage * 3, 8f, player.whoAmI, W5Style.Fire, DamageClass.Ranged);
				SoundEngine.PlaySound(SoundID.Item74, player.Center);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (Main.rand.NextFloat(100f) < w.coronaHeat * 0.4f) {
				Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 30f, -4f), w.coronaHeat >= 70f ? DustID.SolarFlare : DustID.Smoke,
					new Vector2(0, -1.5f), 100, default, 0.9f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Corona Rifle round. ai[0] = 1 for a solar flare round (fired hot): leaves a burning ring on hit.</summary>
	public class CoronaBullet : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			bool hot = Projectile.ai[0] == 1;
			Lighting.AddLight(Projectile.Center, hot ? 1f : 0.5f, hot ? 0.6f : 0.3f, hot ? 0.2f : 0.8f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[0] == 1) {
				target.AddBuff(BuffID.Daybreak, 120);
				if (Projectile.owner == Main.myPlayer) {
					W5.Burst(Projectile.GetSource_FromThis(), target.Center, 64f, (int)(Projectile.damage * 0.5f), 1f, Projectile.owner, W5Style.Fire, DamageClass.Ranged, target.whoAmI);
				}
			}
			else {
				target.AddBuff(BuffID.ShadowFlame, 120);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Projectile.ai[0] == 1 ? new Color(255, 190, 90, 150) : new Color(190, 140, 255, 150);
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.5f, 0.1f);
			return false;
		}
	}
}
