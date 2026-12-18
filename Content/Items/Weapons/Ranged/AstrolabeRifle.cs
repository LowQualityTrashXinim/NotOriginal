using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class AstrolabeRifle : ModItem
	{
		public override void SetDefaults() {
			Item.width = 60;
			Item.height = 22;
			Item.damage = 92;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item40;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 12f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<AstrolabeShot>();
		}

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Astrolabe Rifle bullet. Hits leave a star point.</summary>
	public class AstrolabeShot : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.extraUpdates = 2;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<StarPoint>(),
					(int)(Projectile.damage * 0.4f), 0f, Projectile.owner);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 235, 160, 100), 0.5f, 0.1f);
			return false;
		}
	}

	/// <summary>
	/// A star point left by the Astrolabe Rifle. It links to the previous point (ai[0] = that projectile's index + 1),
	/// and the line between them damages enemies. At most 5 points per player.
	/// </summary>
	public class StarPoint : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void OnSpawn(Terraria.DataStructures.IEntitySource source) {
			// Find the newest other point of the same owner and link to it; remove the oldest if there are too many.
			Projectile newest = null;
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.whoAmI == Projectile.whoAmI || p.type != Type || p.owner != Projectile.owner) {
					continue;
				}
				count++;
				if (newest == null || p.timeLeft > newest.timeLeft) {
					newest = p;
				}
				if (oldest == null || p.timeLeft < oldest.timeLeft) {
					oldest = p;
				}
			}
			if (newest != null) {
				Projectile.ai[0] = newest.whoAmI + 1;
			}
			if (count >= 5 && oldest != null) {
				oldest.Kill();
			}
		}

		private Projectile Linked {
			get {
				int i = (int)Projectile.ai[0] - 1;
				if (i < 0 || i >= Main.maxProjectiles) {
					return null;
				}
				Projectile p = Main.projectile[i];
				return p.active && p.type == Type && p.owner == Projectile.owner ? p : null;
			}
		}

		public override void AI() {
			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.45f, 0.2f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			if (projHitbox.Intersects(targetHitbox)) {
				return true;
			}
			Projectile other = Linked;
			if (other == null) {
				return false;
			}
			float point = 0f;
			return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, other.Center, 8f, ref point);
		}

		public override bool PreDraw(ref Color lightColor) {
			Projectile other = Linked;
			float fade = Projectile.timeLeft < 30 ? Projectile.timeLeft / 30f : 1f;
			if (other != null) {
				Texture2D line = TextureAssets.Projectile[ModContent.ProjectileType<InkLine>()].Value;
				Vector2 diff = other.Center - Projectile.Center;
				Main.EntitySpriteDraw(line, Projectile.Center - Main.screenPosition, null, new Color(255, 230, 150, 0) * 0.7f * fade, diff.ToRotation(),
					new Vector2(0, line.Height / 2f), new Vector2(diff.Length() / line.Width, 4f / line.Height), SpriteEffects.None, 0);
			}
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White * fade, Projectile.rotation, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
