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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Bullets become seeds that grow thorn bushes. Bushes near each other lash vines between them.</summary>
	public class Thornspitter : W5Gun
	{
		public override void SetDefaults() => Gun(30, 20, AmmoID.Bullet, 10f, ItemRarityID.Orange, Item.sellPrice(gold: 2), SoundID.Item11);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<BushSeed>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Thornspitter's thorn bush: grows where a seed lands and pricks anything inside it.</summary>
	public class ThornBush : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft, 240 - Projectile.timeLeft) / 10f);
			// Every half second, lash a vine to each nearby bush of the same owner (each pair once: lower index to higher).
			if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % 30 == 0) {
				foreach (Projectile other in Main.ActiveProjectiles) {
					if (other.type == Type && other.owner == Projectile.owner && other.whoAmI > Projectile.whoAmI
						&& Vector2.Distance(other.Center, Projectile.Center) < 260f) {
						W5.Beam(Projectile.GetSource_FromThis(), Projectile.Center, other.Center, Projectile.damage, Projectile.owner, W5Style.Leaf, DamageClass.Ranged, 12);
					}
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 180);
	}

	/// <summary>Thornspitter seed: plants a thorn bush where it lands. Bushes within reach of each other lash vines between them.</summary>
	public class BushSeed : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 14f);
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 4; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Grass);
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Vector2 spot = Projectile.Center;
			if (WorldHelper.TryFindGround(spot.X, spot.Y, out float ground) && ground - spot.Y < 120f) {
				spot.Y = ground - 13f;
			}
			// Keep at most 6 bushes: remove the oldest.
			int bush = ModContent.ProjectileType<ThornBush>();
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == bush && p.owner == Projectile.owner) {
					count++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (count >= 6 && oldest != null) {
				oldest.Kill();
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), spot, Vector2.Zero, bush, Projectile.damage / 2, 0f, Projectile.owner);
		}
	}
}
