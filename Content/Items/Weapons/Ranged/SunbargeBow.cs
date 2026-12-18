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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Hold to draw. A full draw looses a sun arrow that calls sunbeams down along its flight; a partial draw shoots your arrow.</summary>
	public class SunbargeBow : W5Gun
	{
		public override void SetDefaults() {
			Gun(95, 20, AmmoID.Arrow, 12f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item5, 24, 54);
			Item.channel = true;
			Item.UseSound = null;
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[ModContent.ProjectileType<SunbargeCharge>()] == 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, player.MountedCenter, velocity.SafeNormalize(Vector2.UnitX), ModContent.ProjectileType<SunbargeCharge>(), damage, knockback, player.whoAmI, type);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddTile(TileID.MythrilAnvil).Register();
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
}
