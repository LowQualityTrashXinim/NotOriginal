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
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Arrows become wispfire arrows that brand enemies. The third brand on one enemy detonates and frees three wisp motes.</summary>
	public class WispfireBow : W5Gun
	{
		public override void SetDefaults() => Gun(22, 24, AmmoID.Arrow, 9f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item5, 22, 44);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<WispArrow>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Wispfire Bow arrow: brands enemies. The third brand on one enemy detonates and frees three wisp motes.</summary>
	public class WispArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.arrow = true;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.06f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, -Projectile.velocity * 0.1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 180);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			if (r.wispBrandTime <= 0) {
				r.wispBrands = 0;
			}
			r.wispBrands++;
			r.wispBrandTime = 240;
			if (r.wispBrands >= 3) {
				r.wispBrands = 0;
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 70f, Projectile.damage, 2f, Projectile.owner, W5Style.Fire, DamageClass.Ranged);
				for (int i = 0; i < 3; i++) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2CircularEdge(6f, 6f),
						ModContent.ProjectileType<WispMote>(), Projectile.damage / 2, 0f, Projectile.owner);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.1f);
			return false;
		}
	}

	public class WispMote : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			if (++Projectile.localAI[0] > 10) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f, 0.1f);
				}
			}
			Projectile.rotation += 0.3f;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(130, 255, 220));
			return false;
		}
	}
}
