using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class GlowcapMace : W5Sword
	{
		public override void SetDefaults() => Sword(22, 26, 6.5f, ItemRarityID.Green, Item.sellPrice(gold: 1), 40);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI == Main.myPlayer) {
				Vector2 v = new Vector2(player.direction * Main.rand.NextFloat(3f, 5f), -Main.rand.NextFloat(5f, 7f));
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, v, ModContent.ProjectileType<BouncingCap>(), (int)(damageDone * 0.6f) + 1, 2f, player.whoAmI);
			}
		}

		public override void MeleeEffects(Player player, Rectangle hitbox) {
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(hitbox.TopLeft(), hitbox.Width, hitbox.Height, DustID.GlowingMushroom).noGravity = true;
			}
			// Swing through a bouncing cap to bat it at the nearest enemy for double damage.
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.ModProjectile is BouncingCap cap && !cap.Batted && p.Hitbox.Intersects(hitbox)) {
					NPC t = TargetingHelper.ClosestTarget(p.Center, 600f);
					Vector2 dir = t != null ? (t.Center - p.Center).SafeNormalize(Vector2.UnitX) : new Vector2(player.direction, -0.3f);
					cap.Bat(dir * 15f);
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddIngredient(ItemID.GlowingMushroom, 15).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Glowcap Mace: a glowing mushroom that bounces along the ground three times.</summary>
	public class BouncingCap : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		/// <summary>ai[1] = 1 once the mace has batted this cap at an enemy (see GlowcapMace.MeleeEffects).</summary>
		public bool Batted => Projectile.ai[1] == 1;

		public void Bat(Vector2 velocity) {
			Projectile.ai[1] = 1;
			Projectile.velocity = velocity;
			Projectile.damage *= 2;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 90;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item56 with { Pitch = 0.8f }, Projectile.Center);
		}

		public override void AI() {
			if (!Batted || Projectile.timeLeft < 70) {
				Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 12f);
			}
			Projectile.rotation += Projectile.velocity.X * 0.05f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.25f, 0.6f);
			if (Batted && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GlowingMushroom, -Projectile.velocity * 0.2f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 3) {
				return true;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -Math.Abs(oldVelocity.Y) * 0.75f - 2f;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			SoundEngine.PlaySound(SoundID.Item56 with { Volume = 0.4f, Pitch = 0.4f }, Projectile.Center);
			return false;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}
}
