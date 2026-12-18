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
	/// <summary>Swings alternate a slow sun disc and a fast crescent moon. When a moon catches a sun, they merge into an eclipse.</summary>
	public class UmbraEdge : W5Sword
	{
		public override void SetDefaults() {
			Sword(160, 16, 5f, ItemRarityID.Cyan, Item.sellPrice(gold: 12), 58);
			Item.shoot = ModContent.ProjectileType<UmbraSun>();
			Item.shootSpeed = 10f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.umbraDark = !w.umbraDark;
			int t = w.umbraDark ? ModContent.ProjectileType<UmbraMoon>() : type;
			Projectile.NewProjectile(source, position, velocity * (w.umbraDark ? 1.5f : 0.8f), t, (int)(damage * 0.75f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(14).AddTile(TileID.MythrilAnvil).Register();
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

	/// <summary>UmbraEdge's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class UmbraEdgeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<UmbraEdge>();

		protected override Color BackColor => new Color(80, 30, 130);
		protected override Color MiddleColor => new Color(200, 120, 255);
		protected override Color FrontColor => new Color(255, 230, 160);
		protected override float ScaleAdder => 1.05f;
		protected override float ScaleMulti => 0.7f;
		protected override int MaxHits => 5;
	}
}
