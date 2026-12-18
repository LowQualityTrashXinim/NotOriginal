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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Petals heal you 1 life per hit. At full life they store overgrowth instead; right-click releases it as a bloom burst.</summary>
	public class BloomheartStaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(72, 12, 22, ModContent.ProjectileType<HeartPetal>(), 9f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item8);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.GetModPlayer<Wave6WeaponPlayer>().overgrowth >= 10;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<BloomBurst>(), damage * w.overgrowth / 5, 6f, player.whoAmI);
				w.overgrowth = 0;
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedBy(i * 0.15f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (w.overgrowth >= 10 && Main.rand.NextFloat() < w.overgrowth / 150f) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.PinkTorch, 0, -1f, 100, default, 1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bloomheart petal: heals 1 life on hit; at full life it stores overgrowth instead (see Wave6WeaponPlayer).</summary>
	public class HeartPetal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.2f, 0.35f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner != Main.myPlayer || target.lifeMax <= 5 || target.friendly) {
				return;
			}
			if (owner.statLife < owner.statLifeMax2) {
				owner.statLife++;
				owner.HealEffect(1);
			}
			else {
				Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
				w.overgrowth = Math.Min(Wave6WeaponPlayer.OvergrowthMax, w.overgrowth + 1);
			}
		}
	}

	/// <summary>Bloomheart's right-click: a burst of stored overgrowth.</summary>
	public class BloomBurst : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 200;
			Projectile.height = 200;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Projectile.timeLeft > 24 ? null : false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item105, Projectile.Center);
				for (int i = 0; i < 30; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.PinkTorch, Main.rand.NextVector2CircularEdge(8f, 8f), 100, default, 1.5f).noGravity = true;
				}
			}
			Projectile.rotation += 0.05f;
			Projectile.Opacity = Projectile.timeLeft / 30f;
			Projectile.scale = 0.5f + (30 - Projectile.timeLeft) / 30f * 0.6f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 150, 200));
			return false;
		}
	}
}
