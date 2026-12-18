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
	/// <summary>Casts gather blades around the cursor (up to six). Right-click launches them all at the enemy nearest the cursor; each blade in the volley adds 10%.</summary>
	public class FeintTome : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(46, 8, 16, ModContent.ProjectileType<FeintBlade>(), 1f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), SoundID.Item20);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			List<Projectile> blades = new();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && p.ai[0] == 0) {
					blades.Add(p);
				}
			}
			if (player.altFunctionUse == 2) {
				NPC target = TargetingHelper.ClosestTarget(Main.MouseWorld, 400f);
				foreach (Projectile p in blades) {
					Vector2 to = target != null ? target.Center : Main.MouseWorld;
					p.ai[0] = 1;
					p.velocity = (to - p.Center).SafeNormalize(Vector2.UnitX) * 18f;
					p.damage = (int)(p.damage * (1f + 0.1f * blades.Count));
					p.netUpdate = true;
				}
				if (blades.Count > 0) {
					SoundEngine.PlaySound(SoundID.Item71 with { Pitch = 0.4f }, player.Center);
				}
				return false;
			}
			if (blades.Count < 6) {
				Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0, blades.Count);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	/// <summary>Feint Tome blade: hovers around the cursor (ai[0] = 0, ai[1] = slot) until the right-click launches it (ai[0] = 1).</summary>
	public class FeintBlade : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 600;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1 ? null : false;

		public override void AI() {
			if (Projectile.ai[0] == 0) {
				if (Projectile.owner == Main.myPlayer) {
					float a = Projectile.ai[1] * MathHelper.TwoPi / 6f + Main.GlobalTimeWrappedHourly * 1.5f;
					Vector2 want = Main.MouseWorld + a.ToRotationVector2() * 70f;
					Projectile.velocity = (want - Projectile.Center) * 0.2f;
					if (Main.GameUpdateCount % 10 == 0) {
						Projectile.netUpdate = true;
					}
				}
				Projectile.rotation = (Main.MouseWorld - Projectile.Center).ToRotation() + MathHelper.PiOver2;
				return;
			}
			if (Projectile.timeLeft > 60) {
				Projectile.timeLeft = 60;
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(210, 220, 255, 160), Projectile.ai[0] == 1 ? 0.6f : 0.1f, 0.06f);
			return false;
		}
	}
}
