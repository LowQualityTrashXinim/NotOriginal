using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// Shots on the beat (shown by ticking sparks) deal double damage and wind the spring. Four on-beat shots in a row
	/// fire a ricocheting round that sheds gears. An off-beat shot lets the spring unwind.
	/// </summary>
	public class Escapement : W5Gun
	{
		public override void SetDefaults() => Gun(58, 12, AmmoID.Bullet, 12f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item11);

		private static bool OnBeat => Main.GameUpdateCount % 40 < 8;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			int round = ModContent.ProjectileType<EscapementRound>();
			if (!OnBeat) {
				w.overwind = 0;
				Projectile.NewProjectile(source, position, velocity, round, damage, knockback, player.whoAmI);
				return false;
			}
			w.overwind++;
			bool full = w.overwind >= 4;
			if (full) {
				w.overwind = 0;
			}
			Projectile.NewProjectile(source, position, velocity, round, damage * 2, knockback, player.whoAmI, full ? 1 : 0);
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.4f + w.overwind * 0.1f, Volume = 0.5f }, position);
			return false;
		}

		public override void HoldItem(Player player) {
			if (OnBeat && Main.GameUpdateCount % 40 == 0) {
				int wind = player.GetModPlayer<Wave6WeaponPlayer>().overwind;
				for (int i = 0; i < 4 + wind * 3; i++) {
					Dust.NewDustPerfect(player.Center + new Vector2(player.direction * 24f, -6f), DustID.Copper, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1f).noGravity = true;
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Escapement round: a brass slug. ai[0] = 1 when fired at full overwind: ricochets between enemies, shedding gears.</summary>
	public class EscapementRound : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			if (Projectile.ai[0] == 1) {
				Projectile.penetrate = 5;
				Projectile.scale = 1.5f;
			}
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.35f, 0.1f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.ai[0] != 1 || Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 2; i++) {
				Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<CogShrapnel>(),
					Projectile.damage / 3, 1f, Projectile.owner).DamageType = DamageClass.Ranged;
			}
			NPC next = W5.ClosestExcept(target.Center, 500f, target.whoAmI);
			if (next != null) {
				Projectile.velocity = (next.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * Projectile.velocity.Length();
				Projectile.netUpdate = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Color.White, 0.4f, 0.1f);
			return false;
		}
	}
}
