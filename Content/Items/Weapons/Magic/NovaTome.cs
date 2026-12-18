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
	public class NovaTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(100, 14, 26, ModContent.ProjectileType<NovaStar>(), 10f, ItemRarityID.Yellow, Item.sellPrice(gold: 9), SoundID.Item9);
			Item.width = 28;
			Item.height = 30;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Nova Tome star: swells as it flies, then goes supernova.</summary>
	public class NovaStar : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 70;
		}

		/// <summary>ai[0] = 1 when this star was absorbed by another (no supernova); ai[1] = fused size bonus.</summary>
		public override void AI() {
			Projectile.scale = Math.Min(2f + Projectile.ai[1], Projectile.scale + 0.018f);
			Projectile.velocity *= 0.985f;
			Projectile.rotation += 0.1f;
			// Two of your novas that touch fuse into one bigger, longer-lived star.
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 0) {
				foreach (Projectile other in Main.ActiveProjectiles) {
					if (other.type == Type && other.owner == Projectile.owner && other.whoAmI > Projectile.whoAmI && other.ai[0] == 0
						&& Vector2.Distance(other.Center, Projectile.Center) < 12f * (Projectile.scale + other.scale)) {
						other.ai[0] = 1;
						other.netUpdate = true;
						other.Kill();
						Projectile.ai[1] = Math.Min(1.5f, Projectile.ai[1] + 0.5f);
						Projectile.scale = Math.Min(2f + Projectile.ai[1], Projectile.scale + other.scale * 0.5f);
						Projectile.damage += other.damage / 2;
						Projectile.timeLeft = Math.Max(Projectile.timeLeft, 40);
						Projectile.netUpdate = true;
						SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
						break;
					}
				}
			}
			Lighting.AddLight(Projectile.Center, 1f * Projectile.scale, 0.85f * Projectile.scale, 0.4f * Projectile.scale);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= Projectile.scale;

		public override void OnKill(int timeLeft) {
			if (Projectile.owner == Main.myPlayer && Projectile.ai[0] == 0) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f * Projectile.scale, (int)(Projectile.damage * Projectile.scale * 0.6f), 5f,
					Projectile.owner, W5Style.Star, DamageClass.Magic);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(255, 245, 210, 150);
	}
}
