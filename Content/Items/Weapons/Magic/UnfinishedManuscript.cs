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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class UnfinishedManuscript : ModItem
	{
		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 32;
			Item.damage = 70;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 12;
			Item.useTime = 20;
			Item.useAnimation = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 6);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item8;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<ManuscriptPage>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI, i);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(14).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>
	/// Unfinished Manuscript page. Circles the owner for a moment (ai[0] = slot 0..2), then flies to where the cursor was.
	/// </summary>
	public class ManuscriptPage : ModProjectile
	{
		private const int OrbitTime = 22;
		private ref float Slot => ref Projectile.ai[0];
		private ref float Timer => ref Projectile.ai[1];

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 140;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Timer > OrbitTime;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			Timer++;
			if (Timer <= OrbitTime) {
				float angle = Timer * 0.25f + Slot * MathHelper.TwoPi / 3f;
				Projectile.Center = owner.Center + angle.ToRotationVector2() * 48f;
				Projectile.rotation = angle;
				if (Timer == OrbitTime && Projectile.owner == Main.myPlayer) {
					Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * 17f;
					Projectile.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.4f }, Projectile.Center);
				}
			}
			else {
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			}
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.15f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.Lerp(lightColor, Color.White, 0.5f), Timer > OrbitTime ? 0.4f : 0f, 0.06f);
			return false;
		}
	}
}
