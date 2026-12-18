using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Shroomshot : ModItem
	{
		public override void SetDefaults() {
			Item.width = 46;
			Item.height = 20;
			Item.damage = 18;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 3f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = false;
			Item.shoot = ProjectileID.Bullet;
			Item.useAmmo = AmmoID.Bullet;
			Item.shootSpeed = 9f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			if (type == ProjectileID.Bullet) {
				type = ModContent.ProjectileType<SporeRound>();
				// Every eighth round is a giant one that leaves a spore cloud (see SporeRound).
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				if (++w.shroomShots % 8 == 0) {
					player.GetModPlayer<Wave6WeaponPlayer>().shroomShots = 0;
					damage = (int)(damage * 1.5f);
					giantNext = true;
				}
			}
		}

		public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.Musket).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.TheUndertaker).AddTile(TileID.Anvils).Register();
		}

		private bool giantNext;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (!giantNext) {
				return true;
			}
			giantNext = false;
			Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
			p.scale = 1.6f;
			return false;
		}
	}

	/// <summary>Shroomshot's converted musket ball. Bursts into three spores on impact.</summary>
	public class SporeRound : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 300;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			bool giant = Projectile.scale > 1.3f; // the Shroomshot's every-eighth giant round
			if (giant) {
				Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(),
					Projectile.damage / 2, 0f, Projectile.owner, 1.3f);
				cloud.DamageType = DamageClass.Ranged;
			}
			for (int i = 0; i < (giant ? 7 : 3); i++) {
				Vector2 vel = Main.rand.NextVector2CircularEdge(5f, 5f);
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity * 0.5f, vel,
					ModContent.ProjectileType<FriendlySpore>(), (int)(Projectile.damage * 0.35f), 0f, Projectile.owner);
			}
		}
	}
}
