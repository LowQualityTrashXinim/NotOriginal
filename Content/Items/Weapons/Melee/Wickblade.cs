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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings stoke up to three wisps that circle you. Right-click flings them at your enemies.</summary>
	public class Wickblade : W5Sword
	{
		public override void SetDefaults() {
			Sword(25, 22, 4f, ItemRarityID.Green, Item.sellPrice(gold: 1), 44);
			Item.shoot = ModContent.ProjectileType<WickWisp>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			Item.useStyle = player.altFunctionUse == 2 ? ItemUseStyleID.HoldUp : ItemUseStyleID.Swing;
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			List<Projectile> orbiting = new();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[1] == 0) {
					orbiting.Add(p);
				}
			}
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in orbiting) {
					p.ai[1] = 1;
					p.velocity = (Main.MouseWorld - p.Center).SafeNormalize(Vector2.UnitX) * 12f;
					p.netUpdate = true;
				}
				if (orbiting.Count > 0) {
					SoundEngine.PlaySound(SoundID.Item20, player.Center);
				}
				return false;
			}
			if (orbiting.Count < 3) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, (int)(damage * 0.8f), 1f, player.whoAmI, 0, 0, orbiting.Count);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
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
				if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<Wickblade>()) {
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

	/// <summary>Wickblade's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class WickbladeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Wickblade>();

		protected override Color BackColor => new Color(20, 90, 80);
		protected override Color MiddleColor => new Color(80, 230, 200);
		protected override Color FrontColor => new Color(190, 255, 240);
		protected override float ScaleAdder => 0.85f;
		protected override float ScaleMulti => 0.4f;
		protected override int MaxHits => 3;
	}
}
