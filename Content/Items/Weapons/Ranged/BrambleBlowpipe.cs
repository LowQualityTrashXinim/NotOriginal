using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class BrambleBlowpipe : ModItem
	{
		public override void SetDefaults() {
			Item.width = 38;
			Item.height = 12;
			Item.damage = 14;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item63;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.Seed;
			Item.useAmmo = AmmoID.Dart;
			Item.shootSpeed = 11f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<BrambleDart>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Heartwood>(8).AddIngredient<GlowcapFiber>(8).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Bramble Blowpipe dart: poisons and sheds two splinters on hit.</summary>
	public class BrambleDart : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 15) {
				Projectile.velocity.Y += 0.1f;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 240);
			if (Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 2; i++) {
					Vector2 vel = Projectile.velocity.RotatedBy(i == 0 ? 0.6f : -0.6f) * 0.5f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, vel, ModContent.ProjectileType<Splinter>(), (int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
				}
			}
		}
	}
}
