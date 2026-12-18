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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CanopicStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(85, ModContent.ProjectileType<CanopicJar>(), ItemRarityID.Yellow, Item.sellPrice(gold: 9));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Canopic jar: lobs curse orbs. Enemies that die near it fill it with souls; at four souls it releases a homing spirit.</summary>
	public class CanopicJar : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 34;
			Projectile.friendly = false;
		}

		public override void AI() {
			Settle();
			Projectile.ai[0]++;
			NPC target = SentryTarget(700f);
			if (target != null && Projectile.ai[0] >= 40 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, new Vector2(Main.rand.NextFloat(-3, 3), -6f),
					ModContent.ProjectileType<CanopicCurse>(), Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
			if (Projectile.ai[1] >= 4 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[1] = 0;
				Projectile.netUpdate = true;
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, new Vector2(0, -4f), ModContent.ProjectileType<CanopicSpirit>(),
					Projectile.damage * 4, 3f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
				SoundEngine.PlaySound(SoundID.Zombie53, Projectile.Center);
			}
			if (Projectile.ai[1] > 0 && Main.rand.NextBool(12 - (int)Projectile.ai[1] * 2)) {
				Dust.NewDustDirect(Projectile.Top - new Vector2(6, 4), 12, 4, DustID.Ghost, 0, -1f, 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Called (owner client) when an enemy dies within 300 px of any canopic jar; see <see cref="ReworkNPC"/>.</summary>
		public void AddSoul() {
			Projectile.ai[1] = Math.Min(4, Projectile.ai[1] + 1);
			Projectile.netUpdate = true;
		}
	}

	/// <summary>A curse orb: lobbed up, then it seeks the nearest enemy.</summary>
	public class CanopicCurse : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.rotation += 0.15f;
			if (++Projectile.localAI[0] > 15) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.07f);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Cursed, 60);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(240, 220, 120));
			return false;
		}
	}

	public class CanopicSpirit : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 900f);
			if (t != null && Projectile.timeLeft < 280) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f, 0.06f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.6f, 0.6f);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage / 2, 4f, Projectile.owner, W5Style.Sand, DamageClass.Summon);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 240, 230, 120), 0.5f, 0.08f);
			return false;
		}
	}
}
