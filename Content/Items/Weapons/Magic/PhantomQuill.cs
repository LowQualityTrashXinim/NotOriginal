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
	/// <summary>Dropped by Ink Phantoms. Quills pass through walls; half a second after one ends, the line it wrote strikes along its whole length.</summary>
	public class PhantomQuill : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(68, 8, 12, ModContent.ProjectileType<PhantomQuillBolt>(), 14f, ItemRarityID.Lime, Item.sellPrice(gold: 6), SoundID.Item8);
	}

	/// <summary>Phantom Quill: passes through walls; half a second after it ends, the line it wrote strikes along its whole length.</summary>
	public class PhantomQuillBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
		}

		public override void OnSpawn(IEntitySource source) => Projectile.localAI[1] = 1;

		public override void AI() {
			if (Projectile.localAI[1] == 1) {
				Projectile.localAI[1] = 0;
				Projectile.ai[1] = Projectile.Center.X;
				Projectile.ai[2] = Projectile.Center.Y;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Wraith, Vector2.Zero, 150, default, 1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Confused, 60);

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer) {
				Vector2 start = new(Projectile.ai[1], Projectile.ai[2]);
				Projectile p = R2.Spawn(Projectile, Projectile.Center, Vector2.Zero, ModContent.ProjectileType<DelayedLine>(), Projectile.damage, 0f, start.X, start.Y, 30);
				p.DamageType = DamageClass.Magic;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(150, 120, 220, 150), 0.6f, 0.08f);
			return false;
		}
	}

	/// <summary>Waits ai[2] ticks while showing a faint ink line from (ai[0], ai[1]) to its position, then strikes along it with a beam.</summary>
	public class DelayedLine : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 4;
			Projectile.height = 4;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Vector2 start = new(Projectile.ai[0], Projectile.ai[1]);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Vector2.Lerp(start, Projectile.Center, Main.rand.NextFloat()), DustID.Wraith, Vector2.Zero, 150, default, 0.8f).noGravity = true;
			}
			if (++Projectile.localAI[0] >= Projectile.ai[2]) {
				if (Projectile.owner == Main.myPlayer) {
					W5.Beam(Projectile.GetSource_FromThis(), start, Projectile.Center, Projectile.damage, Projectile.owner, W5Style.Ink, Projectile.DamageType, 14);
				}
				Projectile.Kill();
			}
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}
}
