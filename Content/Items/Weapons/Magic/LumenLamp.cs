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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Hold to shine a cone of light that burns enemies. Drains mana while held.</summary>
	public class LumenLamp : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(16, 6, 20, ModContent.ProjectileType<LumenBeam>(), 0f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item13);
			Item.channel = true;
			Item.width = 22;
			Item.height = 30;
		}

		public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.MountedCenter, Vector2.Zero, type, damage, knockback, player.whoAmI, (Main.MouseWorld - player.MountedCenter).ToRotation());
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.Glass, 5).AddIngredient(ItemID.Torch, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Lumen Lamp: a held cone of light. Damages enemies inside a 300 px, 22 degree cone.</summary>
	public class LumenBeam : ModProjectile
	{
		public const float Range = 300f;
		public const float HalfAngle = 0.38f;

		public override string Texture => "NotOriginal/Content/Projectiles/EchoStrike";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.owner == Main.myPlayer) {
				if (!owner.channel || owner.noItems || owner.CCed || owner.dead) {
					Projectile.Kill();
					return;
				}
				Projectile.localAI[0]++;
				if (Projectile.localAI[0] % 12 == 0 && !owner.CheckMana(owner.HeldItem.mana, true)) {
					Projectile.Kill();
					return;
				}
				float aim = (Main.MouseWorld - owner.MountedCenter).ToRotation();
				if (Math.Abs(MathHelper.WrapAngle(aim - Projectile.ai[0])) > 0.01f) {
					Projectile.ai[0] = aim;
					Projectile.netUpdate = true;
				}
			}
			Projectile.timeLeft = 2;
			Projectile.Center = owner.MountedCenter;
			owner.heldProj = Projectile.whoAmI;
			owner.itemTime = 2;
			owner.itemAnimation = 2;
			owner.ChangeDir(Math.Cos(Projectile.ai[0]) >= 0 ? 1 : -1);
			owner.itemRotation = (float)Math.Atan2(Math.Sin(Projectile.ai[0]) * owner.direction, Math.Cos(Projectile.ai[0]) * owner.direction);
			Vector2 dir = Projectile.ai[0].ToRotationVector2();
			for (int i = 0; i < 3; i++) {
				float d = Main.rand.NextFloat(40f, Range);
				Vector2 pos = owner.MountedCenter + dir.RotatedBy(Main.rand.NextFloat(-HalfAngle, HalfAngle) * d / Range) * d;
				Lighting.AddLight(pos, 0.5f, 0.6f, 0.9f);
			}
			if (Main.rand.NextBool(2)) {
				float d = Main.rand.NextFloat(40f, Range);
				Dust.NewDustPerfect(owner.MountedCenter + dir.RotatedBy(Main.rand.NextFloat(-HalfAngle, HalfAngle)) * d, DustID.GlowingMushroom, dir * 0.5f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 origin = Main.player[Projectile.owner].MountedCenter;
			Vector2 to = targetHitbox.Center.ToVector2() - origin;
			float dist = to.Length();
			if (dist > Range + targetHitbox.Width / 2f) {
				return false;
			}
			float halfWidth = (float)Math.Atan2(targetHitbox.Width / 2f, Math.Max(dist, 1f));
			return Math.Abs(MathHelper.WrapAngle(to.ToRotation() - Projectile.ai[0])) <= HalfAngle + halfWidth;
		}

		public override bool PreDraw(ref Color lightColor) {
			Vector2 origin = Main.player[Projectile.owner].MountedCenter;
			for (int k = -4; k <= 4; k++) {
				Vector2 end = origin + (Projectile.ai[0] + HalfAngle * k / 4f).ToRotationVector2() * Range;
				W5.DrawLine(origin, end, new Color(120, 170, 255, 0) * 0.08f, 22f);
			}
			return false;
		}
	}
}
