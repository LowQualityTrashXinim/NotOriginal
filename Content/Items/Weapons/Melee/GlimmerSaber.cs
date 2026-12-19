using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Each swing adds a circling mote (up to 5); with 5, the next swing launches them all.</summary>
	public class GlimmerSaber : W5Sword
	{
		public override void SetDefaults() {
			Sword(52, 20, 4f, ItemRarityID.Pink, Item.sellPrice(gold: 3));
			Item.shoot = ModContent.ProjectileType<PixieMote>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			int circling = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0f) {
					circling++;
				}
			}
			if (circling >= 5) {
				Vector2 aim = (Main.MouseWorld - player.Center).SafeNormalize(Vector2.UnitX * player.direction);
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0f) {
						p.ai[0] = 1f;
						p.velocity = aim.RotatedByRandom(0.25f) * 16f;
						p.damage = damage;
						p.netUpdate = true;
					}
				}
				SoundEngine.PlaySound(SoundID.Item9, player.Center);
			}
			else {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage / 2, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RoyalGelatin>(6).AddIngredient<PrismShard>(12).AddIngredient(ItemID.PixieDust, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Glimmer Saber mote. ai[0] = 0 while circling, 1 once launched.</summary>
	public class PixieMote : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (owner.dead || !owner.active) {
				Projectile.Kill();
				return;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.4f, 0.7f);
			if (Projectile.ai[0] == 0f) {
				int index = 0;
				int count = 0;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == Type && p.owner == Projectile.owner && p.ai[0] == 0f) {
						if (p.whoAmI < Projectile.whoAmI) {
							index++;
						}
						count++;
					}
				}
				float angle = Main.GlobalTimeWrappedHourly * 3f + MathHelper.TwoPi * index / Math.Max(1, count);
				Vector2 goal = owner.Center + angle.ToRotationVector2() * 46f;
				Projectile.velocity = (goal - Projectile.Center) * 0.3f;
			}
			else {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
				if (target != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 16f, 0.08f);
				}
				if (Projectile.timeLeft > 90) {
					Projectile.timeLeft = 90;
				}
			}
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.PinkFairy, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 220, 255, 100), 0.4f, 0.1f);
			return false;
		}
	}

	/// <summary>GlimmerSaber's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class GlimmerSaberSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<GlimmerSaber>();

		protected override Color BackColor => new Color(150, 60, 150);
		protected override Color MiddleColor => new Color(255, 140, 255);
		protected override Color FrontColor => new Color(255, 220, 255);
	}
}
