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
	/// <summary>Bandaged hands burst from the ground under the cursor. Enemies they kill rise as mummies that fight for you (up to three).</summary>
	public class BookOfTheDead : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(105, 14, 24, ModContent.ProjectileType<TombHand>(), 1f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item103);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			for (int i = -1; i <= 1; i++) {
				float x = at.X + i * 40f;
				float y = WorldHelper.TryFindGround(x, at.Y, out float g) ? g + 10f : at.Y + 30f;
				Projectile.NewProjectile(source, new Vector2(x, y), new Vector2(0, -9f), type, damage, 6f, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PharaohsGilt>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Book of the Dead: a bandaged hand that bursts from the ground. Enemies it kills rise as mummies that fight for you.</summary>
	public class TombHand : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 36;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 40;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.86f;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 10f);
			if (Projectile.localAI[0]++ == 0) {
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, 10, DustID.Sand, 0, -3f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life > 0 || Projectile.owner != Main.myPlayer || target.lifeMax <= 5) {
				return;
			}
			R2.Cap(Projectile.owner, ModContent.ProjectileType<RisenMummy>(), 3);
			R2.Spawn(Projectile, target.Center, new Vector2(0, -3f), ModContent.ProjectileType<RisenMummy>(), Projectile.damage / 2, 3f);
		}
	}

	/// <summary>A risen mummy: walks after enemies for 8 s, clawing what it touches.</summary>
	public class RisenMummy : ModProjectile
	{
		public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 480;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Math.Abs(Projectile.velocity.X - oldVelocity.X) > 0.1f && Projectile.velocity.Y == 0f) {
				Projectile.velocity.Y = -6f; // hop over obstacles
			}
			return false;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
			float want = t == null ? 0f : Math.Sign(t.Center.X - Projectile.Center.X) * 3.5f;
			Projectile.velocity.X = MathHelper.Lerp(Projectile.velocity.X, want, 0.1f);
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 10f);
			if (Projectile.velocity.X != 0) {
				Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0 ? -1 : 1;
			}
			if (Math.Abs(Projectile.velocity.X) > 0.5f && ++Projectile.frameCounter > 8) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Rectangle src = tex.Frame(1, 3, 0, Projectile.frame);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + new Vector2(0, Projectile.gfxOffY), src, lightColor * Projectile.Opacity * 0.9f, 0f, src.Size() / 2f, 1f,
				Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}
}
