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
	/// <summary>No ammo. The shell breaks into five snowballs; each grows (size and +damage) while rolling on the ground, up to 3x.</summary>
	public class AvalancheLauncher : ModItem
	{
		public override void SetDefaults() {
			Item.width = 54;
			Item.height = 26;
			Item.damage = 60;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 34;
			Item.useAnimation = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 6f;
			Item.UseSound = SoundID.Item61;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SnowShell>();
			Item.shootSpeed = 11f;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.sellPrice(gold: 5);
		}

		public override Vector2? HoldoutOffset() => new Vector2(-12f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SnowShell : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SnowBallFriendly;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 120;
			Projectile.scale = 1.4f;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.2f, 14f);
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item51, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 5; i++) {
				Vector2 v = new Vector2(MathHelper.Lerp(-6f, 6f, i / 4f), -4f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.velocity, v, ModContent.ProjectileType<RollingSnowball>(), Projectile.damage / 2, 3f, Projectile.owner);
			}
		}
	}

	public class RollingSnowball : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SnowBallFriendly;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += Projectile.velocity.X * 0.08f;
			if (Projectile.velocity.Y == 0f || Projectile.oldVelocity.Y > 0f && Projectile.velocity.Y == 0f) {
				Projectile.ai[0] = Math.Min(1f, Projectile.ai[0] + 0.012f);
			}
			float s = 1f + Projectile.ai[0] * 2f;
			if (Math.Abs(Projectile.scale - s) > 0.05f) {
				Projectile.Resize((int)(14 * s), (int)(14 * s));
				Projectile.scale = s;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			modifiers.SourceDamage *= Projectile.scale;
			target.AddBuff(BuffID.Frostburn, 120);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X * 0.8f;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = 0f;
				if (Math.Abs(Projectile.velocity.X) < 4f) {
					Projectile.velocity.X = Math.Sign(Projectile.velocity.X == 0 ? 1 : Projectile.velocity.X) * 4f;
				}
			}
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 10; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Snow);
			}
		}
	}
}
