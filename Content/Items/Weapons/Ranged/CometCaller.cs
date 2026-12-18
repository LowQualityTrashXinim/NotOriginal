using System;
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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Arrows fly up out of sight and fall as comets on the cursor.</summary>
	public class CometCaller : W5Gun
	{
		public override void SetDefaults() => Gun(92, 20, AmmoID.Arrow, 10f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item5, 24, 52);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			Vector2 from = target + new Vector2(Main.rand.NextFloat(-160f, 160f), -720f);
			Vector2 v = (target - from).SafeNormalize(Vector2.UnitY) * 20f;
			Projectile.NewProjectile(source, from, v, ModContent.ProjectileType<CometShot>(), damage, knockback, player.whoAmI, target.X, target.Y);
			for (int i = 0; i < 5; i++) {
				Dust.NewDustPerfect(position, DustID.YellowStarDust, new Vector2(Main.rand.NextFloat(-1, 1), -6f), 100, default, 1.1f).noGravity = true;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.FallenStar, 10).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Comet Caller comet: falls from the sky onto ai[0], ai[1] and bursts.</summary>
	public class CometShot : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 10;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			if (Projectile.Center.Y > Projectile.ai[1] - 40f) {
				Projectile.tileCollide = true;
			}
			Lighting.AddLight(Projectile.Center, 0.9f, 0.8f, 0.4f);
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.YellowStarDust, 0, 0, 100, default, 1.1f).noGravity = true;
			}
		}

		// Comets that land near the last impact within 2 s chain: each link widens the crater, and the fourth calls three more comets.
		public override void OnKill(int timeLeft) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
			if (w.cometTime > 0 && Vector2.Distance(w.cometLast, Projectile.Center) < 130f) {
				w.cometChain++;
			}
			else {
				w.cometChain = 0;
			}
			w.cometLast = Projectile.Center;
			w.cometTime = 120;
			float radius = 60f + w.cometChain * 25f;
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, radius, Projectile.damage / 2 * (1 + w.cometChain / 2), 2f, Projectile.owner, W5Style.Star, DamageClass.Ranged);
			if (w.cometChain >= 3 && Projectile.ai[2] == 0) {
				w.cometChain = 0;
				SoundEngine.PlaySound(SoundID.Item88, Projectile.Center);
				for (int k = -1; k <= 1; k++) {
					Vector2 to = Projectile.Center + new Vector2(k * 140f, 0);
					Vector2 from = to + new Vector2(Main.rand.NextFloat(-120f, 120f), -720f);
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, (to - from).SafeNormalize(Vector2.UnitY) * 20f, Type, Projectile.damage, Projectile.knockBack,
						Projectile.owner, to.X, to.Y, 1);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 240, 190, 150), 0.5f, 0.07f);
			return false;
		}
	}
}
