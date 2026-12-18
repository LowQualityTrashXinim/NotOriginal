using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class ReflectionScepter : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 1f;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 120;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<MirrorShardBuff>();
			Item.shoot = ModContent.ProjectileType<MirrorShardMinion>();
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			position = Main.MouseWorld;
			player.LimitPointToPlayerReachableArea(ref position);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			var projectile = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, Main.myPlayer);
			projectile.originalDamage = Item.damage;
			return false;
		}
	}

	public class MirrorShardBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MirrorShardMinion>();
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
		public override string Texture => "NotOriginal/Content/Items/Weapons/Summon/MirrorShardMinion";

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
