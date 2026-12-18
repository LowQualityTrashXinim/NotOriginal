using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SpectrumRepeater : ModItem
	{
		private int colour;

		public override void SetDefaults() {
			Item.width = 50;
			Item.height = 24;
			Item.damage = 30;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 9;
			Item.useAnimation = 9;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 11f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<SpectrumBullet>(), damage, knockback, player.whoAmI, colour);
			// (All three colours on one enemy within 2 s cause a white burst: see SpectrumBullet.)
			colour = (colour + 1) % 3;
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismShard>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Spectrum Repeater bullet. ai[0] = colour: 0 red (burn), 1 green (poison), 2 blue (chill).</summary>
	public class SpectrumBullet : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/PrismBolt";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.extraUpdates = 1;
			Projectile.scale = 0.75f;
		}

		public override void AI() {
			Lighting.AddLight(Projectile.Center, PrismBolt.ColorOf(Projectile.ai[0]).ToVector3() * 0.4f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			switch ((int)Projectile.ai[0]) {
				case 0: target.AddBuff(BuffID.OnFire, 180); break;
				case 1: target.AddBuff(BuffID.Poisoned, 240); break;
				default: target.AddBuff(ModContent.BuffType<Chilled>(), 180); break;
			}
			if (Projectile.owner == Main.myPlayer) {
				ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
				r.spectrumMask |= 1 << Math.Clamp((int)Projectile.ai[0], 0, 2);
				r.spectrumTime = 120;
				if (r.spectrumMask == 7) {
					r.spectrumMask = 0;
					W5.Burst(Projectile.GetSource_FromThis(), target.Center, 80f, Projectile.damage * 3, 3f, Projectile.owner, W5Style.Light, DamageClass.Ranged);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.6f, Volume = 0.6f }, target.Center);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = PrismBolt.ColorOf(Projectile.ai[0]);
			c.A = 120;
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.4f, 0.1f);
			return false;
		}
	}
}
