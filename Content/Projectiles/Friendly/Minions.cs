using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>Shared logic for the mod's flying minions: staying alive, idling behind the owner and picking targets.</summary>
	public abstract class FloatingMinion : ModProjectile
	{
		protected abstract int BuffType { get; }

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.tileCollide = false;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
		}

		public override bool? CanCutTiles() => false;

		protected bool CheckActive(Player owner) {
			if (owner.dead || !owner.active) {
				owner.ClearBuff(BuffType);
				return false;
			}
			if (owner.HasBuff(BuffType)) {
				Projectile.timeLeft = 2;
			}
			return true;
		}

		protected Vector2 IdlePosition(Player owner, float height = 48f, float spacing = 36f) {
			Vector2 idle = owner.Center;
			idle.Y -= height;
			idle.X += (16 + Projectile.minionPos * spacing) * -owner.direction;
			return idle;
		}

		/// <summary>Teleports home if too far away and pushes apart overlapping minions of the same owner.</summary>
		protected void KeepTidy(Player owner, Vector2 idle) {
			if (Main.myPlayer == owner.whoAmI && Vector2.Distance(idle, Projectile.Center) > 2000f) {
				Projectile.Center = idle;
				Projectile.velocity *= 0.1f;
				Projectile.netUpdate = true;
			}
			foreach (Projectile other in Main.ActiveProjectiles) {
				if (other.whoAmI != Projectile.whoAmI && other.owner == Projectile.owner && other.type == Projectile.type
					&& Vector2.Distance(other.Center, Projectile.Center) < Projectile.width) {
					Projectile.velocity += (Projectile.Center - other.Center).SafeNormalize(Vector2.UnitX) * 0.05f;
				}
			}
		}

		/// <summary>Returns the owner's whip/right-click target if valid, otherwise the closest enemy in range.</summary>
		protected NPC FindTarget(Player owner, float range) {
			if (owner.HasMinionAttackTargetNPC) {
				NPC npc = Main.npc[owner.MinionAttackTargetNPC];
				if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < range * 1.5f) {
					return npc;
				}
			}
			NPC best = null;
			float bestDist = range;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy()) {
					continue;
				}
				float d = Vector2.Distance(npc.Center, Projectile.Center);
				bool closeToOwner = Vector2.Distance(owner.Center, Projectile.Center) < range;
				if (d < bestDist && closeToOwner) {
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}

		protected void MoveTowards(Vector2 destination, float speed, float inertia) {
			Vector2 desired = (destination - Projectile.Center);
			if (desired.Length() > speed) {
				desired = desired.SafeNormalize(Vector2.Zero) * speed;
			}
			Projectile.velocity = (Projectile.velocity * (inertia - 1) + desired) / inertia;
		}
	}

	/// <summary>Sproutling Staff minion: a little sapling that floats behind you and spits seeds.</summary>
	public class SproutlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<SproutlingBuff>();
		private ref float ShootTimer => ref Projectile.ai[0];

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 26;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 600f);

			if (target != null) {
				// Hover a little above and to the side of the target and shoot at it.
				Vector2 spot = target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -160 : 160, -90);
				MoveTowards(spot, 7f, 20f);
				ShootTimer++;
				if (ShootTimer >= 45) {
					ShootTimer = 0;
					if (Main.myPlayer == Projectile.owner) {
						Vector2 vel = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel,
							ModContent.ProjectileType<SproutSeed>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
					}
					SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.5f }, Projectile.Center);
				}
				Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
			}
			else {
				ShootTimer = 0;
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 12f : 5f, dist > 600 ? 40f : 25f);
				Projectile.spriteDirection = owner.direction;
			}

			Projectile.rotation = Projectile.velocity.X * 0.04f;
			if (++Projectile.frameCounter >= 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.08f);
		}
	}

	/// <summary>Reflection Scepter minion: a mirror shard that dashes through enemies and leaves damaging afterimages.</summary>
	public class MirrorShardMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<MirrorShardBuff>();
		private ref float State => ref Projectile.ai[0];
		private ref float Timer => ref Projectile.ai[1];

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 60f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 900f);
			Timer++;

			if (target == null) {
				State = 0;
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle + new Vector2(0, (float)System.Math.Sin(Main.GameUpdateCount * 0.05f + Projectile.minionPos) * 8f), dist > 600 ? 18f : 8f, 18f);
				Projectile.rotation = Projectile.rotation.AngleLerp(0f, 0.1f);
			}
			else if (State == 0) {
				// Line up beside the target before dashing.
				Vector2 side = target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 200f;
				MoveTowards(side, 16f, 10f);
				Projectile.rotation = (target.Center - Projectile.Center).ToRotation() + MathHelper.PiOver2;
				if (Timer > 20) {
					State = 1;
					Timer = 0;
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 26f;
					Projectile.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
				}
			}
			else {
				// Dashing straight through; drop an afterimage every few ticks.
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
				if (Main.myPlayer == Projectile.owner && Timer % 4 == 0) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<MirrorAfterimage>(), (int)(Projectile.damage * 0.3f), 0f, Projectile.owner, Projectile.rotation);
				}
				if (Timer > 16) {
					State = 0;
					Timer = 0;
					Projectile.velocity *= 0.3f;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.4f, 0.45f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 230, 255, 150), State == 1 ? 0.6f : 0.25f);
			return false;
		}
	}

	/// <summary>Stationary, fading afterimage left by the Mirror Shard minion's dash.</summary>
	public class MirrorAfterimage : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/MirrorShardMinion";

		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.ai[0];
			Projectile.Opacity = Projectile.timeLeft / 20f * 0.6f;
		}

		public override Color? GetAlpha(Color lightColor) => new Color(180, 200, 255, 0) * Projectile.Opacity;
	}
}
