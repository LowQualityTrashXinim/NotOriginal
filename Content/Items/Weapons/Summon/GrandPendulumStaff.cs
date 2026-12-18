using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class GrandPendulumStaff : SentryStaff
	{
		protected override bool PlaceInAir => true;

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 160;
			Item.DamageType = DamageClass.Summon;
			Item.sentry = true;
			Item.mana = 20;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.knockBack = 8f;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item113;
			Item.shoot = ModContent.ProjectileType<GrandPendulum>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 12).AddIngredient(ItemID.FragmentStardust, 10).AddIngredient<StarlitPlume>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>
	/// Grand Pendulum sentry: a weight on a chain that swings through enemies below the anchor.
	/// Only the weight deals damage.
	/// </summary>
	public class GrandPendulum : ModProjectile
	{
		private const float ChainLength = 170f;
		private Vector2 Weight => Projectile.Center + new Vector2((float)System.Math.Sin(SwingAngle), (float)System.Math.Cos(SwingAngle)) * ChainLength;
		private float SwingAngle => (float)System.Math.Sin(Projectile.localAI[0] * 0.045f) * 1.25f;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.sentry = true;
			Projectile.timeLeft = Projectile.SentryLifeTime;
			Projectile.tileCollide = false;
			Projectile.netImportant = true;
			Projectile.penetrate = -1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.localAI[0]++;
			Lighting.AddLight(Weight, 0.5f, 0.45f, 0.6f);
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 w = Weight;
			Rectangle weight = new Rectangle((int)w.X - 26, (int)w.Y - 26, 52, 52);
			return weight.Intersects(targetHitbox);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Texture2D line = TextureAssets.Projectile[ModContent.ProjectileType<InkLine>()].Value;
			Vector2 diff = Weight - Projectile.Center;
			Main.EntitySpriteDraw(line, Projectile.Center - Main.screenPosition, null, new Color(200, 190, 230), diff.ToRotation(),
				new Vector2(0, line.Height / 2f), new Vector2(diff.Length() / line.Width, 3f / line.Height), SpriteEffects.None, 0);
			// Anchor gem, then the weight (the texture is the weight).
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.White, 0f, tex.Size() / 2f, 0.4f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(tex, Weight - Main.screenPosition, null, Color.White, -SwingAngle, tex.Size() / 2f, 1f, SpriteEffects.None, 0);
			return false;
		}
	}
}
