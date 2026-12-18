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
	/// <summary>Dropped by Sun Priests. Hold to grow a sun at the staff's tip (mana drains while it grows); release to fling it.</summary>
	public class Sunstaff : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() {
			Defaults(90, 6, 20, ModContent.ProjectileType<HeldSun>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 8), SoundID.Item20);
			Item.channel = true;
			Item.UseSound = null;
		}

		public override bool CanShoot(Player player) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == Item.shoot && p.owner == player.whoAmI && p.ai[1] == 0) {
					return false;
				}
			}
			return true;
		}
	}

	/// <summary>Sunstaff: hold to grow a sun at the staff's tip (mana drains while it grows), release to fling it. Bigger suns hit harder and wider.</summary>
	public class HeldSun : ModProjectile
	{
		private float Growth => Projectile.ai[0];
		private bool Flung => Projectile.ai[1] == 1;

		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool? CanDamage() => Flung ? null : false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Projectile.rotation += 0.05f;
			Projectile.scale = 0.6f + Growth * 1.4f;
			Lighting.AddLight(Projectile.Center, 1f * Projectile.scale, 0.85f * Projectile.scale, 0.4f * Projectile.scale);
			if (Flung) {
				if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 20 == 0) {
					W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 50f + Growth * 90f, (int)(Projectile.damage * (0.4f + Growth)), 2f, Projectile.owner, W5Style.Light, DamageClass.Magic);
				}
				return;
			}
			if (!owner.active || owner.dead || owner.noItems || owner.CCed) {
				Projectile.Kill();
				return;
			}
			Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			if (Projectile.owner == Main.myPlayer) {
				Vector2 now = (Main.MouseWorld - owner.MountedCenter).SafeNormalize(Vector2.UnitX);
				if (Vector2.Distance(now, aim) > 0.05f) {
					Projectile.velocity = now;
					Projectile.netUpdate = true;
				}
				aim = now;
			}
			Projectile.Center = owner.MountedCenter + aim * (34f + Growth * 20f);
			owner.ChangeDir(aim.X > 0 ? 1 : -1);
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.itemRotation = MathF.Atan2(aim.Y * owner.direction, aim.X * owner.direction);
			if (owner.channel) {
				Projectile.timeLeft = 2;
				if (Projectile.owner == Main.myPlayer && Growth < 1f && Main.GameUpdateCount % 6 == 0) {
					if (owner.CheckMana(owner.HeldItem, 3, true)) {
						owner.manaRegenDelay = (int)owner.maxRegenDelay;
						Projectile.ai[0] = Math.Min(1f, Growth + 0.05f);
						Projectile.netUpdate = true;
					}
				}
				return;
			}
			// Released.
			Projectile.ai[1] = 1;
			Projectile.velocity = aim * 7f;
			Projectile.timeLeft = 150;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item20, Projectile.Center);
		}

		public override bool ShouldUpdatePosition() => Flung;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 210, 120));
			return false;
		}
	}
}
