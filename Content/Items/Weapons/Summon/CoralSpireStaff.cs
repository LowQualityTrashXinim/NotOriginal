using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CoralSpireStaff : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 36;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 2f;
			Item.value = Item.sellPrice(gold: 3);
			Item.rare = ItemRarityID.LightRed;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<CoralSpire>();
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.FindSentryRestingSpot(type, out int worldX, out int worldY, out int _);
			int half = ContentSamples.ProjectilesByType[type].height / 2;
			Projectile.NewProjectileDirect(source, new Vector2(worldX, worldY - half), Vector2.Zero, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
			player.UpdateMaxTurrets();
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddIngredient(ItemID.Coral, 3).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Coral Spire sentry. Sits on the ground and fires water bolts.</summary>
	public class CoralSpire : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 44;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = false;
			return true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) => false;

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity.X = 0f;
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.4f, 10f);
			Projectile.ai[0]++;
			Player owner = Main.player[Projectile.owner];
			NPC target = null;
			if (owner.HasMinionAttackTargetNPC && Main.npc[owner.MinionAttackTargetNPC].CanBeChasedBy()
				&& Vector2.Distance(Main.npc[owner.MinionAttackTargetNPC].Center, Projectile.Center) < 800f) {
				target = Main.npc[owner.MinionAttackTargetNPC];
			}
			target ??= TargetingHelper.ClosestTarget(Projectile.Center, 800f, true);
			if (target != null && Projectile.ai[0] >= 40) {
				Projectile.ai[0] = 0;
				if (Projectile.owner == Main.myPlayer) {
					Vector2 from = Projectile.Top + new Vector2(0, 8);
					Vector2 vel = (target.Center - from).SafeNormalize(Vector2.UnitY) * 12f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, vel, ModContent.ProjectileType<SentryWaterBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
				}
				SoundEngine.PlaySound(SoundID.Item21 with { Volume = 0.4f }, Projectile.Center);
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.25f, 0.3f);
		}
	}

	public class SentryWaterBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
			ProjectileID.Sets.SentryShot[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(170, 230, 255, 120), 0.4f, 0.1f);
			return false;
		}
	}
}
