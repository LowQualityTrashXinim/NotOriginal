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
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Crystals shatter into seeking shards on enemies; on walls they embed as clusters that shoot shards for 5 s.</summary>
	public class GeodeWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(16, 6, 24, ModContent.ProjectileType<GeodeCrystal>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item43);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(10).AddIngredient(ItemID.Amethyst, 3).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Geode Wand crystal. Hits an enemy: shatters into four shards. Hits a wall: embeds as a cluster that shoots shards for 5 s (up to 3).</summary>
	public class GeodeCrystal : ModProjectile
	{
		private bool Embedded => Projectile.ai[0] == 1;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override bool? CanDamage() => Embedded ? false : null;

		public override void AI() {
			if (Embedded) {
				Projectile.velocity = Vector2.Zero;
				Lighting.AddLight(Projectile.Center, 0.4f, 0.2f, 0.6f);
				if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[0] % 40 == 0) {
					NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 380f, true);
					if (t != null) {
						R2.Spawn(Projectile, Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 10f, ModContent.ProjectileType<GeodeShard>(), Projectile.damage / 2);
					}
				}
				return;
			}
			Projectile.rotation += 0.2f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (Projectile.owner == Main.myPlayer) {
				R2.Cap(Projectile.owner, Type, 4); // 3 embedded + this one
			}
			Projectile.ai[0] = 1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.position += oldVelocity.SafeNormalize(Vector2.Zero) * 4f;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f }, Projectile.Center);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 4; i++) {
					R2.Spawn(Projectile, Projectile.Center, (i * MathHelper.PiOver2 + 0.4f).ToRotationVector2() * 8f, ModContent.ProjectileType<GeodeShard>(), Projectile.damage / 2);
				}
			}
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GemAmethyst);
			}
		}
	}

	public class GeodeShard : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (++Projectile.localAI[0] > 8) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 300f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f, 0.08f);
				}
			}
		}
	}
}
