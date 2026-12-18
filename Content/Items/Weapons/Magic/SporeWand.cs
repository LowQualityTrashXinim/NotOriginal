using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class SporeWand : ModItem
	{
		public override void SetStaticDefaults() {
			Item.staff[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 36;
			Item.height = 36;
			Item.damage = 17;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 8;
			Item.useTime = 28;
			Item.useAnimation = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item34;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<FriendlySporeCloud>();
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Casting while standing in one of your own spore clouds consumes it: five seeker spores burst out instead.
			foreach (Projectile c in Main.ActiveProjectiles) {
				if (c.type == type && c.owner == player.whoAmI && Vector2.Distance(c.Center, player.Center) < 70f) {
					c.Kill();
					for (int i = 0; i < 5; i++) {
						Projectile s = Projectile.NewProjectileDirect(source, player.Center, Main.rand.NextVector2CircularEdge(5f, 5f), ModContent.ProjectileType<SeekerSpore>(),
							damage, 0f, player.whoAmI);
						s.DamageType = DamageClass.Magic;
					}
					SoundEngine.PlaySound(SoundID.Item34 with { Pitch = 0.5f }, player.Center);
					return false;
				}
			}
			// The cloud appears at the cursor, up to 420 px away.
			Vector2 target = Main.MouseWorld;
			Vector2 offset = target - player.Center;
			if (offset.Length() > 420f) {
				target = player.Center + offset.SafeNormalize(Vector2.UnitX) * 420f;
			}
			Projectile p = Projectile.NewProjectileDirect(source, target, Vector2.Zero, type, damage, knockback, player.whoAmI, 1.3f);
			p.timeLeft = 150;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.GlowingMushroom, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Mycelial Locket spore: hunts the nearest enemy.</summary>
	public class SeekerSpore : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Gloomcap/SporeBullet";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.ai[0]++;
			if (Projectile.ai[0] > 10) {
				NPC target = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				if (target != null) {
					Vector2 desired = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 9f;
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, desired, 0.08f);
				}
			}
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.05f, 0.15f, 0.4f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
