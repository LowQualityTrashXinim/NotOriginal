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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Dropped by Clockwork Drones. Right-click marks the enemy nearest the cursor for your drones to focus.</summary>
	public class DroneRemote : W5MinionStaff
	{
		public override void SetDefaults() => Staff(50, ModContent.BuffType<RemoteDroneBuff>(), ModContent.ProjectileType<RemoteDrone>(), ItemRarityID.Pink, Item.sellPrice(gold: 4));

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.mana = player.altFunctionUse == 2 ? 0 : 10;
			Item.UseSound = player.altFunctionUse == 2 ? SoundID.Item115 : SoundID.Item44;
			return player.altFunctionUse != 2 || player.ownedProjectileCounts[Item.shoot] > 0;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				NPC target = TargetingHelper.ClosestTarget(Main.MouseWorld, 240f);
				if (target != null) {
					Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
					w.droneMark = target.whoAmI;
					w.droneMarkTime = 600;
					for (int i = 0; i < 16; i++) {
						Dust.NewDustPerfect(target.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.RedTorch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
					}
				}
				return false;
			}
			return base.Shoot(player, source, position, velocity, type, damage, knockback);
		}
	}

	public class RemoteDroneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<RemoteDrone>();
	}

	/// <summary>Drone: fires lasers. Right-click with the remote to mark the enemy nearest the cursor; drones focus it, and every 3 s fire a joined beam.</summary>
	public class RemoteDrone : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<RemoteDroneBuff>();

		public override string Texture => "NotOriginal/Content/Items/Weapons/Summon/GyroDrone";

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 18;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 60f, 30f);
			KeepTidy(owner, idle);
			Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
			NPC marked = w.droneMarkTime > 0 && Main.npc[w.droneMark].CanBeChasedBy() ? Main.npc[w.droneMark] : null;
			NPC target = marked ?? FindTarget(owner, 650f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				float side = (Projectile.minionPos % 2 == 0 ? -1 : 1) * (180f + Projectile.minionPos * 10f);
				MoveTowards(target.Center + new Vector2(side, -120f), 10f, 15f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 25 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 16f, ModContent.ProjectileType<RemoteLaser>(), Projectile.damage, 1f);
				}
				if (marked != null && Projectile.owner == Main.myPlayer && Main.GameUpdateCount % 180 == (ulong)(Projectile.minionPos * 2 % 180)) {
					W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, marked.Center, Projectile.damage * 2, Projectile.owner, W5Style.Electric, DamageClass.Summon, 16);
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 3) % 2;
		}
	}

	public class RemoteLaser : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 4;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 6;
			Projectile.height = 6;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.2f, 0.2f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 120, 120, 100), 0.6f, 0.15f);
			return false;
		}
	}
}
