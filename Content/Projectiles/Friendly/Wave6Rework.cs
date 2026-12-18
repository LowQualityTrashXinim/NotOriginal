using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons;
using NotOriginal.Content.Projectiles.Hostile;

// Weapon rework, batch 1: own projectiles for the 24 wave 6 melee and ranged weapons.
// Owner-client rule: anything that spawns more projectiles checks Projectile.owner == Main.myPlayer.
namespace NotOriginal.Content.Projectiles.Friendly
{
	// ================================================================== shared bases
	/// <summary>
	/// Base for projectiles that stick into an NPC. ai[0] = stuck NPC index + 1 (0 while flying).
	/// While stuck it follows the NPC at the offset where it hit and stops dealing contact damage.
	/// </summary>
	public abstract class StickingProjectile : ModProjectile
	{
		protected int StuckTo => (int)Projectile.ai[0] - 1;
		protected bool Stuck => Projectile.ai[0] > 0;
		protected virtual int StuckTime => 600;

		public override void SendExtraAI(System.IO.BinaryWriter writer) => writer.WriteVector2(offset);
		public override void ReceiveExtraAI(System.IO.BinaryReader reader) => offset = reader.ReadVector2();

		protected Vector2 offset;

		public override void AI() {
			if (Stuck) {
				NPC npc = Main.npc[StuckTo];
				if (!npc.active || npc.dontTakeDamage) {
					Projectile.Kill();
					return;
				}
				Projectile.Center = npc.Center + offset;
				Projectile.velocity = Vector2.Zero;
				Projectile.gfxOffY = npc.gfxOffY;
				StuckAI(npc);
				return;
			}
			FlyAI();
		}

		protected virtual void FlyAI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		protected virtual void StuckAI(NPC npc) { }

		public override bool? CanDamage() => Stuck ? false : null;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Stuck || !target.active || target.life <= 0) {
				return;
			}
			Projectile.ai[0] = target.whoAmI + 1;
			offset = (Projectile.Center - target.Center) * 0.7f;
			Projectile.timeLeft = StuckTime;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
			Projectile.netUpdate = true;
		}

		/// <summary>Number of this owner's projectiles of type <paramref name="type"/> stuck in <paramref name="npc"/>.</summary>
		public static int CountIn(NPC npc, int type, int owner) {
			int n = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == owner && (int)p.ai[0] - 1 == npc.whoAmI) {
					n++;
				}
			}
			return n;
		}
	}

	/// <summary>
	/// Held while the use button is down; charges up to <see cref="MaxCharge"/> ticks and fires on release.
	/// The item spawns it with the ammo projectile type in ai[0] and its full shot damage as damage.
	/// The velocity holds the aim direction (owner client sets it, synced with netUpdate).
	/// </summary>
	public abstract class ChargeHeld : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Hostile/HOrb";

		protected abstract int MaxCharge { get; }
		protected float Charge => Math.Min(1f, Projectile.localAI[0] / MaxCharge);
		protected abstract void Release(Player owner, Vector2 aim, float charge);
		protected virtual void ChargeEffects(Player owner, Vector2 aim, float charge) { }

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.hide = true;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool PreDraw(ref Color lightColor) => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!owner.active || owner.dead || owner.noItems || owner.CCed) {
				Projectile.Kill();
				return;
			}
			if (Projectile.owner == Main.myPlayer) {
				Vector2 aim = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
				if (Vector2.Distance(aim, Projectile.velocity.SafeNormalize(Vector2.UnitX)) > 0.05f) {
					Projectile.velocity = aim;
					Projectile.netUpdate = true;
				}
			}
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Projectile.Center = owner.MountedCenter;
			owner.ChangeDir(dir.X > 0 ? 1 : -1);
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.itemRotation = MathF.Atan2(dir.Y * owner.direction, dir.X * owner.direction);

			if (owner.channel) {
				Projectile.timeLeft = 2;
				float before = Charge;
				Projectile.localAI[0]++;
				if (before < 1f && Charge >= 1f) {
					SoundEngine.PlaySound(SoundID.MaxMana, owner.Center);
				}
				ChargeEffects(owner, dir, Charge);
				return;
			}
			if (Projectile.owner == Main.myPlayer) {
				Release(owner, dir, Charge);
			}
			Projectile.Kill();
		}
	}

	// ================================================================== melee
	/// <summary>Clawpick: a pebble that ricochets off the ground once.</summary>
	public class ClawPebble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.05f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.localAI[1]++ > 0) {
				return true;
			}
			if (Math.Abs(Projectile.velocity.Y - oldVelocity.Y) > 0.1f) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				Projectile.velocity.X = -oldVelocity.X * 0.6f;
			}
			SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.4f, Pitch = 0.4f }, Projectile.Center);
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			}
		}
	}

	/// <summary>Clawpick combo finisher: a boulder that rolls along the ground, crushing what it passes.</summary>
	public class ClawBoulder : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.4f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.04f;
			if (Projectile.velocity.Y == 0f && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 4), Projectile.width, 4, DustID.Dirt, -Projectile.velocity.X * 0.2f, -1f);
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f) {
				return true; // hit a wall
			}
			Projectile.velocity.Y = 0f;
			return false;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.6f }, Projectile.Center);
			for (int i = 0; i < 14; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone, Main.rand.NextFloat(-3, 3), Main.rand.NextFloat(-4, 0));
			}
		}
	}

	/// <summary>
	/// Wickblade wisp. ai[1] = 0 while orbiting the owner (ai[2] = slot), 1 once flung (homes in on enemies).
	/// Orbiting wisps stay alive while the owner holds the Wickblade.
	/// </summary>
	public class WickWisp : ModProjectile
	{
		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 3;
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 300;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool? CanDamage() => Projectile.ai[1] == 1 ? null : false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.frameCounter++;
			if (Projectile.frameCounter % 6 == 0) {
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
			if (Projectile.ai[1] == 0) {
				if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<Items.Weapons.Melee.Wickblade>()) {
					Projectile.Kill();
					return;
				}
				Projectile.timeLeft = 300;
				float a = Main.GlobalTimeWrappedHourly * 3f + Projectile.ai[2] * MathHelper.TwoPi / 3f;
				Projectile.Center = owner.MountedCenter + new Vector2(MathF.Cos(a) * 42f, MathF.Sin(a) * 18f - 8f);
				Projectile.velocity = Vector2.Zero;
				return;
			}
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
			if (target != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 14f, 0.12f);
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, -Projectile.velocity * 0.2f, 100, default, 1.1f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(180, 255, 235, 120), Projectile.ai[1] == 1 ? 0.6f : 0.15f, 0.08f);
			return false;
		}
	}

	/// <summary>Mossmaul: a mossy shockwave that raises a thorn spike every so often as it travels.</summary>
	public class MossWave : FWave
	{
		public override string Texture => "NotOriginal/Content/Projectiles/Friendly/MossWave";

		public override void AI() {
			base.AI();
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 8 == 0) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Bottom, Vector2.Zero, ModContent.ProjectileType<MossSpike>(),
					Projectile.damage / 2 + 1, 1f, Projectile.owner, Projectile.ai[1]);
				p.DamageType = Projectile.DamageType;
			}
		}
	}

	/// <summary>A thorn that juts out of the ground and sinks back. ai[0] = size multiplier (0 counts as 1).</summary>
	public class MossSpike : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			Projectile.scale = Projectile.ai[0] > 0 ? Projectile.ai[0] : 1f;
			Vector2 bottom = Projectile.Center;
			Projectile.Bottom = bottom;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			float life = 24 - Projectile.timeLeft;
			Projectile.Opacity = life < 4 ? life / 4f : Projectile.timeLeft / 10f;
			if (life == 1) {
				for (int i = 0; i < 4; i++) {
					Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Grass, 0, -3f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 120);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float grow = Math.Min(1f, (24 - Projectile.timeLeft) / 4f);
			Rectangle src = new Rectangle(0, 0, tex.Width, (int)(tex.Height * grow));
			Vector2 pos = Projectile.Bottom - Main.screenPosition + new Vector2(0, 2);
			Main.EntitySpriteDraw(tex, pos, src, lightColor * Projectile.Opacity, 0f, new Vector2(tex.Width / 2f, src.Height), Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Riposte: the crossing counter-slash after a successful parry. Hits everything in it once.</summary>
	public class RiposteSlash : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 110;
			Projectile.height = 110;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.3f }, Projectile.Center);
			}
			Projectile.Opacity = Projectile.timeLeft / 14f;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetCrit();

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float grow = 0.6f + (14 - Projectile.timeLeft) / 14f * 0.6f;
			Color c = new Color(230, 235, 255, 0) * Projectile.Opacity;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, pos, null, c, MathHelper.PiOver4, tex.Size() / 2f, grow, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, c, -MathHelper.PiOver4, tex.Size() / 2f, grow, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Gearsaw shrapnel: a spinning cog fragment, thrown out when gears are detonated.</summary>
	public class CogShrapnel : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.5f;
			Projectile.velocity *= 0.98f;
			Projectile.velocity.Y += 0.12f;
		}
	}

	/// <summary>Petalstorm: a petal that spirals out from the swing, then seeks enemies. Hits build the bloom meter.</summary>
	public class StormPetal : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] < 18) {
				Projectile.velocity = Projectile.velocity.RotatedBy(Projectile.ai[0] * 0.12f) * 0.97f;
			}
			else {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.1f);
				}
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.15f, 0.3f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.petalBloom = Math.Min(Wave6WeaponPlayer.BloomMax, w.petalBloom + 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Petalstorm's full-bloom finisher: a vortex of petals that drags enemies in and shreds them.</summary>
	public class PetalVortex : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 160;
			Projectile.height = 160;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Projectile.velocity *= 0.94f;
			Projectile.rotation -= 0.15f;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 150 - Projectile.timeLeft) / 15f);
			Lighting.AddLight(Projectile.Center, 0.8f, 0.3f, 0.6f);
			if (Main.netMode != NetmodeID.MultiplayerClient) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && !npc.boss && npc.knockBackResist > 0f && Vector2.Distance(npc.Center, Projectile.Center) < 260f) {
						npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * 5f, 0.08f * npc.knockBackResist);
					}
				}
			}
			for (int i = 0; i < 2; i++) {
				Vector2 off = Main.rand.NextVector2CircularEdge(80f, 80f);
				Dust.NewDustPerfect(Projectile.Center + off, DustID.PinkTorch, off.RotatedBy(MathHelper.PiOver2) * 0.06f - off * 0.03f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Color c = new Color(255, 170, 215, 0) * Projectile.Opacity;
			Main.EntitySpriteDraw(tex, pos, null, c * 0.8f, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, c * 0.5f, -Projectile.rotation * 1.4f, tex.Size() / 2f, 0.65f, SpriteEffects.None, 0);
			return false;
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
				if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<Items.Weapons.Melee.KhopeshOfKings>()) {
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

	/// <summary>Umbra Edge sun disc. If a crescent moon from the same owner catches it, they merge into an eclipse.</summary>
	public class UmbraSun : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 80;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation += 0.3f;
			Projectile.velocity *= 0.985f;
			Lighting.AddLight(Projectile.Center, 1f, 0.8f, 0.3f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Daybreak, 180);

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(255, 210, 120));
			return false;
		}
	}

	/// <summary>Umbra Edge crescent: fast; merges with a sun disc it touches into an eclipse burst.</summary>
	public class UmbraMoon : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 60;
			Projectile.tileCollide = false;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation();
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.9f);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int sun = ModContent.ProjectileType<UmbraSun>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == sun && p.owner == Projectile.owner && Vector2.Distance(p.Center, Projectile.Center) < 34f) {
					Vector2 at = (p.Center + Projectile.Center) / 2f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<EclipseBurst>(), (p.damage + Projectile.damage) * 2, 6f, Projectile.owner);
					p.Kill();
					Projectile.Kill();
					return;
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 180);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 160, 255, 160), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>The eclipse: a large ring that hits everything once, then leaves a corona that keeps burning for a second.</summary>
	public class EclipseBurst : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 220;
			Projectile.height = 220;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 60;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override bool? CanDamage() => Projectile.timeLeft > 50 ? null : false;

		public override void AI() {
			if (Projectile.localAI[0]++ == 0) {
				SoundEngine.PlaySound(SoundID.Item74, Projectile.Center);
				for (int i = 0; i < 40; i++) {
					Vector2 v = Main.rand.NextVector2CircularEdge(9f, 9f);
					Dust.NewDustPerfect(Projectile.Center, i % 2 == 0 ? DustID.SolarFlare : DustID.Shadowflame, v, 100, default, 1.6f).noGravity = true;
				}
			}
			Projectile.Opacity = Projectile.timeLeft / 60f;
			Lighting.AddLight(Projectile.Center, 1f, 0.7f, 1f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float grow = 0.5f + (60 - Projectile.timeLeft) / 60f * 0.7f;
			Vector2 pos = Projectile.Center - Main.screenPosition;
			Main.EntitySpriteDraw(tex, pos, null, new Color(255, 220, 150, 0) * Projectile.Opacity, Projectile.localAI[0] * 0.05f, tex.Size() / 2f, grow * 1.1f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, pos, null, new Color(40, 0, 70, 200) * Projectile.Opacity, 0f, tex.Size() / 2f, grow * 0.6f, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Meridian: where two meridian lines cross, a star node forms and bursts into eight shards after half a second.</summary>
	public class StarNode : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.2f;
			Projectile.scale = 0.6f + (30 - Projectile.timeLeft) / 30f * 0.8f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.8f, 1f);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 8; i++) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (i * MathHelper.PiOver4).ToRotationVector2() * 12f,
					ModContent.ProjectileType<MeridianShard>(), Projectile.damage, 2f, Projectile.owner);
				p.DamageType = DamageClass.Melee;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(150, 210, 255));
			return false;
		}
	}

	public class MeridianShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 40;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 10f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 230, 255, 100), 0.6f, 0.1f);
			return false;
		}
	}

	/// <summary>Apotheosis: a holy spear that falls on the cursor, lodges in the ground, then bursts. Hits build Ascension.</summary>
	public class HolySpear : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		// ai[0] = target Y: the spear only collides with tiles once it is near that height, so it can be called down from above.
		public override void AI() {
			if (Projectile.ai[1] == 1) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.timeLeft / 20f;
				return;
			}
			Projectile.tileCollide = Projectile.Center.Y > Projectile.ai[0] - 16f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.7f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Lodge();
			return false;
		}

		private void Lodge() {
			if (Projectile.ai[1] == 1) {
				return;
			}
			Projectile.ai[1] = 1;
			Projectile.timeLeft = 20;
			Projectile.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 8f;
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 2f, Projectile.owner, W5Style.Light, DamageClass.Melee);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.AddAscension(1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 220, 150), Projectile.ai[1] == 1 ? 0f : 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Shambler's Club: a glowing spore planted in an enemy. Enough spores in one enemy burst together.</summary>
	public class StickySpore : StickingProjectile
	{
		protected override int StuckTime => 300;

		public override void OnSpawn(IEntitySource source) {
			if (Stuck) {
				offset = Projectile.Center - Main.npc[StuckTo].Center;
			}
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
		}

		protected override void StuckAI(NPC npc) {
			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.6f);
			if (Main.rand.NextBool(12)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, new Vector2(0, -0.6f), 100, default, 0.8f).noGravity = true;
			}
		}

		/// <summary>Pops this spore: a small burst at its position. Owner client only.</summary>
		public void Pop() {
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 56f, Projectile.damage, 2f, Projectile.owner, W5Style.Spore, DamageClass.Melee);
			}
			Projectile.Kill();
		}
	}

	/// <summary>Echo Knight's Blade: a spectral slash on the target. ai[0] = combo level (1–5); level 5 is a full sweeping arc.</summary>
	public class EchoSlash : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 16;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
			if (Projectile.ai[0] >= 5) {
				Projectile.scale = 2f;
				Projectile.Resize(140, 140);
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.25f;
			Projectile.Opacity = Projectile.timeLeft / 16f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(190, 170, 255, 0) * Projectile.Opacity, Projectile.rotation,
				tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}

	// ================================================================== ranged
	/// <summary>Pebble Shotsling charge: hold to wind up, release to fling 2–6 pebbles. A full wind-up adds a heavy stone.</summary>
	public class ShotslingCharge : ChargeHeld
	{
		protected override int MaxCharge => 50;

		protected override void ChargeEffects(Player owner, Vector2 aim, float charge) {
			if (Main.rand.NextFloat() < charge * 0.4f) {
				Dust.NewDustPerfect(owner.MountedCenter + aim * 20f, DustID.Stone, Main.rand.NextVector2Circular(1f, 1f), 0, default, 0.8f).noGravity = true;
			}
		}

		protected override void Release(Player owner, Vector2 aim, float charge) {
			int count = 2 + (int)(charge * 4);
			float speed = 7f + charge * 6f;
			for (int i = 0; i < count; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim.RotatedByRandom(0.22f) * speed * Main.rand.NextFloat(0.85f, 1.1f),
					ModContent.ProjectileType<SlingPebble>(), Projectile.damage, Projectile.knockBack, owner.whoAmI);
			}
			if (charge >= 1f) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim * speed, ModContent.ProjectileType<SlingPebble>(),
					Projectile.damage * 3, Projectile.knockBack * 2f, owner.whoAmI, 1);
			}
			SoundEngine.PlaySound(SoundID.Item5 with { Pitch = -0.2f + charge * 0.3f }, owner.Center);
		}
	}

	/// <summary>Shotsling pebble. ai[0] = 1 for the heavy stone (bigger, pierces, shatters into gravel).</summary>
	public class SlingPebble : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 1.8f;
				Projectile.Resize(18, 18);
				Projectile.penetrate = 3;
			}
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.22f, 14f);
			Projectile.rotation += Projectile.velocity.X * 0.04f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Stone);
			}
			if (Projectile.ai[0] == 1 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-4, 4), Main.rand.NextFloat(-6, -2)),
						Type, Projectile.damage / 4 + 1, 0f, Projectile.owner);
				}
			}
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

	/// <summary>Thornspitter seed: plants a thorn bush where it lands. Bushes within reach of each other lash vines between them.</summary>
	public class BushSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Vector2 spot = Projectile.Center;
			if (WorldHelper.TryFindGround(spot.X, spot.Y, out float ground) && ground - spot.Y < 120f) {
				spot.Y = ground - 13f;
			}
			// Keep at most 6 bushes: remove the oldest.
			int bush = ModContent.ProjectileType<ThornBush>();
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == bush && p.owner == Projectile.owner) {
					count++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (count >= 6 && oldest != null) {
				oldest.Kill();
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero, bush, Projectile.damage / 2, 0f, Projectile.owner);
		}
	}

	/// <summary>Duelist's Longbow focused shot: always crits, pierces, and leaves a steel glint on whatever it passes.</summary>
	public class DuelArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 5;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() => Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SetCrit();

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustPerfect(target.Center, DustID.Silver, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(230, 235, 255, 200), 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Escapement round: a brass slug. ai[0] = 1 when fired at full overwind: ricochets between enemies, shedding gears.</summary>
	public class EscapementRound : ModProjectile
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
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.penetrate = 5;
				Projectile.scale = 1.5f;
			}
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.35f, 0.1f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[0] != 1 || Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<CogShrapnel>(),
					Projectile.damage / 3, 1f, Projectile.owner).DamageType = DamageClass.Ranged;
			}
			NPC next = W5.ClosestExcept(target.Center, 500f, target.whoAmI);
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Projectile.velocity.Length();
				Projectile.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>Pollen Cannon shell: lobbed; sticks where it lands and blooms into a pollen flower.</summary>
	public class PollenShell : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
			Projectile.rotation += 0.15f;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.5f, Pitch = 0.5f }, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int flower = ModContent.ProjectileType<PollenFlower>();
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == flower && p.owner == Projectile.owner) {
					count++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (count >= 3) {
				oldest?.Kill();
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity.SafeNormalize(Vector2.Zero) * 6f, Vector2.Zero, flower,
				Projectile.damage / 2, 0f, Projectile.owner);
		}
	}

	/// <summary>Pollen flower: a planted bloom that shoots petals at nearby enemies for 4 seconds. Right-click the cannon to detonate them all.</summary>
	public class PollenFlower : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.scale = Math.Min(1f, Projectile.localAI[0] / 12f);
			Projectile.rotation += 0.02f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.45f);
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] > 12 && Projectile.localAI[0] % 18 == 0) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 420f, true);
				if (t != null) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 10f,
						ModContent.ProjectileType<StormPetal>(), Projectile.damage, 0f, Projectile.owner, Main.rand.NextBool() ? 1 : -1);
					p.DamageType = DamageClass.Ranged;
					p.localAI[0] = 18; // skip the spiral: aim straight away
				}
			}
		}

		/// <summary>Detonate: owner client only.</summary>
		public void Detonate() {
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage * 3, 3f, Projectile.owner, W5Style.Petal, DamageClass.Ranged);
			Projectile.Kill();
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.5f), Projectile.rotation, tex.Size() / 2f,
				Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Sunbarge Bow charge: hold to draw; a full draw looses a sun arrow that calls sunbeams down along its flight.</summary>
	public class SunbargeCharge : ChargeHeld
	{
		protected override int MaxCharge => 45;

		protected override void ChargeEffects(Player owner, Vector2 aim, float charge) {
			if (charge >= 1f && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(owner.MountedCenter + aim * 24f + Main.rand.NextVector2Circular(6f, 6f), DustID.GoldFlame, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			}
		}

		protected override void Release(Player owner, Vector2 aim, float charge) {
			float speed = 10f + charge * 8f;
			int damage = (int)(Projectile.damage * (0.6f + charge * 0.9f));
			if (charge >= 1f) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim * speed, ModContent.ProjectileType<SunbargeArrow>(), damage, Projectile.knockBack, owner.whoAmI);
				SoundEngine.PlaySound(SoundID.Item122, owner.Center);
			}
			else {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), owner.MountedCenter, aim * speed, (int)Projectile.ai[0], damage, Projectile.knockBack, owner.whoAmI);
				SoundEngine.PlaySound(SoundID.Item5, owner.Center);
			}
		}
	}

	public class SunbargeArrow : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 4;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 1f, 0.85f, 0.4f);
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 14 == 0) {
				Vector2 at = Projectile.Center;
				W5.Beam(Projectile.GetSource_FromThis(), at - new Vector2(0, 500f), at + new Vector2(0, 160f), Projectile.damage / 3, Projectile.owner, W5Style.Light,
					DamageClass.Ranged, 14);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Daybreak, 180);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 240, 190, 200), 0.6f, 0.06f);
			return false;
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

	/// <summary>
	/// Sextant Gun round: bounces to the next enemy up to twice. Once it has struck three different enemies,
	/// starlight lines join them into a triangle that hits everything along its edges.
	/// </summary>
	public class SextantBullet : ModProjectile
	{
		private readonly Vector2[] hits = new Vector2[3];
		private int hitCount;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 0.9f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			if (hitCount < 3) {
				hits[hitCount++] = target.Center;
			}
			if (hitCount == 3) {
				hitCount = 4; // only once
				for (int i = 0; i < 3; i++) {
					W5.Beam(Projectile.GetSource_FromThis(), hits[i], hits[(i + 1) % 3], Projectile.damage, Projectile.owner, W5Style.Star, DamageClass.Ranged, 18);
				}
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f }, target.Center);
				return;
			}
			NPC next = W5.ClosestExcept(target.Center, 600f, target.whoAmI);
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Math.Max(12f, Projectile.velocity.Length());
				Projectile.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 230, 255, 150), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Last Rites shard: splits into three smaller shards when it hits something.</summary>
	public class RiteShard : ModProjectile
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
			Projectile.timeLeft = 150;
			Projectile.extraUpdates = 1;
		}

		/// <summary>ai[0] = 1 for the split children (no further split, shorter life).</summary>
		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.scale = 0.7f;
				Projectile.timeLeft = 40;
			}
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.9f, 0.85f, 0.6f);
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] == 1 || Projectile.owner != Main.myPlayer || timeLeft == 0) {
				return;
			}
			for (int i = -1; i <= 1; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Projectile.oldVelocity.RotatedBy(i * 0.4f) * 0.6f, Type,
					Projectile.damage / 2, 0f, Projectile.owner, 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 220, 150), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>Last Rites' seventh shot: a slow bell of light that tolls three times (a widening ring each toll), then shatters.</summary>
	public class RiteBell : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 100;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity *= 0.95f;
			Projectile.rotation = (float)Math.Sin(Projectile.timeLeft * 0.2f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.75f);
			if (Projectile.timeLeft % 30 == 0 && Projectile.timeLeft < 100) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.5f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					float radius = 90f + (100 - Projectile.timeLeft) * 1.2f;
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, radius, Projectile.damage, 3f, Projectile.owner, W5Style.Light, DamageClass.Ranged);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 10; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (i * MathHelper.TwoPi / 10).ToRotationVector2() * 11f,
					ModContent.ProjectileType<RiteShard>(), Projectile.damage / 2, 0f, Projectile.owner, 1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(255, 245, 200));
			return false;
		}
	}

	/// <summary>Jackal Fangs: a fang that lodges in its target. Right-click rips every lodged fang out for bonus damage.</summary>
	public class JackalFang : StickingProjectile
	{
		protected override int StuckTime => 480;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
		}

		protected override void FlyAI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 14f);
			base.FlyAI();
		}

		/// <summary>Rip the fang out: a hit for its stored damage plus a little bleed. Owner client only.</summary>
		public void Rip() {
			if (Stuck) {
				NPC npc = Main.npc[StuckTo];
				if (npc.active && npc.CanBeChasedBy()) {
					Player owner = Main.player[Projectile.owner];
					owner.ApplyDamageToNPC(npc, (int)(Projectile.damage * 1.5f), 0f, 0, false, DamageClass.Ranged);
					npc.AddBuff(BuffID.Bleeding, 240);
					for (int i = 0; i < 6; i++) {
						Dust.NewDustPerfect(Projectile.Center, DustID.Blood, (Projectile.Center - npc.Center).SafeNormalize(Vector2.UnitY) * 3f + Main.rand.NextVector2Circular(2f, 2f));
					}
				}
			}
			Projectile.Kill();
		}
	}

	/// <summary>
	/// Hollow Longbow echo: replays your shot from where you stood. It waits ai[1] ticks, invisible and harmless, then flies.
	/// </summary>
	public class HollowEcho : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private bool Waiting => Projectile.localAI[0] < Projectile.ai[1];

		public override bool? CanDamage() => Waiting ? false : null;

		public override bool ShouldUpdatePosition() => !Waiting;

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			return !Waiting;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Waiting) {
				Projectile.Opacity = 0f;
				return;
			}
			if (Projectile.localAI[0] == Projectile.ai[1] + 1) {
				SoundEngine.PlaySound(SoundID.Item5 with { Pitch = 0.4f, Volume = 0.5f }, Projectile.Center);
			}
			Projectile.Opacity = 0.8f;
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.05f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.3f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			if (Waiting) {
				return false;
			}
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(190, 170, 255, 120), 0.6f, 0.08f);
			return false;
		}
	}

	// ================================================================== per-NPC weapon state
	/// <summary>Per-NPC marks used by reworked weapons. Kept on the owner's client (where the hits are computed).</summary>
	public class ReworkNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int wispBrands;
		public int wispBrandTime;
		public int dawnMark;
		public int duskMark;
		public int knells;
		public int knellTime;
		public int shades;
		public int shadeTime;
		public int serpentHits;
		public int serpentTime;
		public int kaleidoId = -1;
		public int kaleidoHits;
		public int vineHits;
		public int vineTime;
		public int spectrumMask;
		public int spectrumTime;
		public int leafHits;
		public int leafTime;

		public override void ResetEffects(NPC npc) {
			if (wispBrandTime > 0) {
				wispBrandTime--;
			}
			if (dawnMark > 0) {
				dawnMark--;
			}
			if (duskMark > 0) {
				duskMark--;
			}
			if (knellTime > 0) {
				knellTime--;
			}
			if (shadeTime > 0) {
				shadeTime--;
			}
			if (serpentTime > 0 && --serpentTime == 0) {
				serpentHits = 0;
			}
			if (vineTime > 0 && --vineTime == 0) {
				vineHits = 0;
			}
			if (spectrumTime > 0 && --spectrumTime == 0) {
				spectrumMask = 0;
			}
			if (leafTime > 0 && --leafTime == 0) {
				leafHits = 0;
			}
		}

		// Canopic jars collect the souls of enemies that die near them. HitEffect runs on every client,
		// so the jar's owner counts it locally and syncs the jar.
		public override void HitEffect(NPC npc, NPC.HitInfo hit) {
			if (npc.life > 0 || npc.lifeMax <= 5 || npc.friendly || Main.netMode == NetmodeID.Server) {
				return;
			}
			int jar = ModContent.ProjectileType<CanopicJar>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == jar && p.owner == Main.myPlayer && Vector2.Distance(p.Center, npc.Center) < 300f && p.ModProjectile is CanopicJar j) {
					j.AddSoul();
					break;
				}
			}
		}
	}
}
