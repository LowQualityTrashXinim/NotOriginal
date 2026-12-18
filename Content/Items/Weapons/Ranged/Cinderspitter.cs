using System;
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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Cinderspitter : W5Gun
	{
		public override void SetDefaults() {
			Gun(22, 6, AmmoID.Gel, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item34, 50, 22);
			Item.useAnimation = 18;
			Item.shoot = ModContent.ProjectileType<StickyEmber>();
		}

		public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextBool(3);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<StickyEmber>();
			velocity = velocity.RotatedByRandom(0.15f) * Main.rand.NextFloat(0.85f, 1.1f);
			position += velocity.SafeNormalize(Vector2.Zero) * 30f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddIngredient(ItemID.HellstoneBar, 5).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Cinderspitter ember: falls, sticks to the ground and keeps burning.</summary>
	public class StickyEmber : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/NPCs/Cinderbell/HostileEmber";

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 140;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 10f);
				Projectile.velocity.X *= 0.98f;
			}
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Lighting.AddLight(Projectile.Center, 0.7f * Projectile.Opacity, 0.35f * Projectile.Opacity, 0.05f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, -1f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Projectile.ai[0] = 1f;
			Projectile.velocity = Vector2.Zero;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override Color? GetAlpha(Color lightColor) => new Color(255, 200, 120, 100) * Projectile.Opacity;
	}
}
