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
	public class KeepersCenser : W5SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() => Sentry(20, ModContent.ProjectileType<KeeperLantern>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Keeper's Censer lantern: shoots homing flames, and its glow sets nearby enemies alight.</summary>
	public class KeeperLantern : W6AirSentry
	{
		protected override int Rate => 45;

		protected override void Fire(NPC target) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 7f,
				ModContent.ProjectileType<KeeperFlame>(), Projectile.damage, 1f, Projectile.owner);
			p.DamageType = DamageClass.Summon;
		}

		protected override void Idle() {
			Lighting.AddLight(Projectile.Center, 0.3f, 0.8f, 0.7f);
			if (Main.netMode != NetmodeID.MultiplayerClient && Projectile.ai[0] % 30 == 0) {
				foreach (NPC npc in Main.ActiveNPCs) {
					if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < 180f) {
						npc.AddBuff(BuffID.OnFire, 90);
					}
				}
			}
		}
	}

	public class KeeperFlame : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			if (++Projectile.frameCounter > 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f, 0.07f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(120, 255, 220));
			return false;
		}
	}
}
