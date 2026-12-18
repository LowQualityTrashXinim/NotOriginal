using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class OrreryStaff : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 78;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 16;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 4f;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Yellow;
			Item.UseSound = SoundID.Item105;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<OrreryPlanet>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 centre = Main.MouseWorld;
			Projectile.NewProjectile(source, centre, Vector2.Zero, type, damage, knockback, player.whoAmI, centre.X, centre.Y);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Orrery Staff planet: orbits the point where it was cast, grinding enemies. (ai[0], ai[1]) = centre.</summary>
	public class OrreryPlanet : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Vector2 centre = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			float radius = MathHelper.Min(70f, Projectile.localAI[0] * 4f);
			float angle = Projectile.localAI[0] * 0.12f;
			Projectile.Center = centre + angle.ToRotationVector2() * radius;
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.1f;
			Projectile.Opacity = Projectile.timeLeft < 20 ? Projectile.timeLeft / 20f : 1f;
			Lighting.AddLight(Projectile.Center, 0.45f, 0.4f, 0.3f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}
}
