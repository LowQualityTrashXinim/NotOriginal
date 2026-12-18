using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class CinderChimeRod : SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 22;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item83;
			Item.shoot = ModContent.ProjectileType<CinderChime>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Cinder Chime Rod sentry: a floating bell that tolls a shockwave when enemies are close.</summary>
	public class CinderChime : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 34;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.ai[0]++;
			Projectile.rotation = (float)System.Math.Sin(Projectile.ai[0] * 0.05f) * 0.15f;
			NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 220f);
			if (target != null && Projectile.ai[0] >= 80) {
				Projectile.ai[0] = 0;
				SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);
				if (Projectile.owner == Main.myPlayer) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
						ModContent.ProjectileType<ReverbShockwave>(), Projectile.damage, 3f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.3f, 0.08f);
		}
	}
}
