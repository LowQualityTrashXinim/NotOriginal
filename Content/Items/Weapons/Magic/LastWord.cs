using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class LastWord : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 48;
			Item.height = 48;
			Item.damage = 300;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 30;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 6f;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item117;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<LastWordGlyph>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Projectile.NewProjectile(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<MirrorEssence>(12)
				.AddIngredient(ItemID.LunarBar, 10)
				.AddIngredient<ArchiveFragment>(10)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	/// <summary>
	/// Last Word: a glyph at the cursor that charges, detonates, then detonates again at half power (the echo).
	/// </summary>
	public class LastWordGlyph : ModProjectile
	{
		private const int Charge = 30;
		private const int EchoAt = 52;
		private const float Radius = 170f;
		private ref float Timer => ref Projectile.ai[0];

		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = EchoAt + 16;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => (Timer >= Charge && Timer < Charge + 4) || (Timer >= EchoAt && Timer < EchoAt + 4);

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			Vector2 c = Projectile.Center;
			Vector2 closest = new Vector2(MathHelper.Clamp(c.X, targetHitbox.Left, targetHitbox.Right), MathHelper.Clamp(c.Y, targetHitbox.Top, targetHitbox.Bottom));
			return Vector2.Distance(c, closest) <= Radius;
		}

		public override void AI() {
			Timer++;
			Projectile.velocity = Vector2.Zero;
			Projectile.rotation += 0.05f + Timer * 0.004f;
			if (Timer == Charge || Timer == EchoAt) {
				bool echo = Timer == EchoAt;
				if (echo) {
					Projectile.ResetLocalNPCHitImmunity();
					Projectile.damage /= 2;
				}
				SoundEngine.PlaySound((echo ? SoundID.Item62 : SoundID.Item14) with { Pitch = echo ? 0.4f : -0.3f }, Projectile.Center);
				if (Main.netMode != NetmodeID.Server) {
					for (int i = 0; i < 50; i++) {
						Dust d = Dust.NewDustPerfect(Projectile.Center, echo ? DustID.PurpleTorch : DustID.GemDiamond, Main.rand.NextVector2Circular(12f, 12f), 0, default, 1.6f);
						d.noGravity = true;
					}
					Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, echo ? 4f : 8f, 6f, 12, 1200f));
				}
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.55f, 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			var tex = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
			float scale;
			float alpha;
			if (Timer < Charge) {
				scale = 0.4f + Timer / Charge * 0.6f;
				alpha = Timer / Charge;
			}
			else {
				scale = 1f + (Timer - Charge) * 0.04f;
				alpha = 1f - (Timer - Charge) / (Projectile.timeLeft + Timer - Charge);
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(230, 220, 255, 0) * alpha, Projectile.rotation, tex.Size() / 2f, scale, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
			return false;
		}
	}
}
