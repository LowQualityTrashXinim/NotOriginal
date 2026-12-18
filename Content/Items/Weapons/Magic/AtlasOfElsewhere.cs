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
	/// <summary>Right-click opens a portal at the cursor (two at most). Bolts that enter one portal leave the other, aimed at an enemy and 60% stronger.</summary>
	public class AtlasOfElsewhere : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(175, 10, 14, ModContent.ProjectileType<AtlasBolt>(), 10f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item8);
			Item.width = 28;
			Item.height = 30;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				int portal = ModContent.ProjectileType<AtlasPortal>();
				Projectile oldest = null;
				int n = 0;
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.type == portal && p.owner == player.whoAmI) {
						n++;
						if (oldest == null || p.timeLeft < oldest.timeLeft) {
							oldest = p;
						}
					}
				}
				if (n >= 2) {
					oldest?.Kill();
				}
				Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, portal, 0, 0f, player.whoAmI);
				SoundEngine.PlaySound(SoundID.Item6, Main.MouseWorld);
				return false;
			}
			return true;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddIngredient(ItemID.Book).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Atlas of Elsewhere portal (right-click; up to two). Bolts that enter one leave the other, aimed at the nearest enemy, empowered.</summary>
	public class AtlasPortal : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 40;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 1200;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.08f;
			Projectile.scale = Math.Min(1f, ++Projectile.localAI[0] / 12f);
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 30f);
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.9f);
		}

		/// <summary>The owner's other portal, if any.</summary>
		public Projectile Partner() {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == Type && p.owner == Projectile.owner && p.whoAmI != Projectile.whoAmI) {
					return p;
				}
			}
			return null;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(120, 180, 255));
			return false;
		}
	}

	/// <summary>Atlas bolt. ai[0] = 1 once it has passed through a portal (only once; +60% damage).</summary>
	public class AtlasBolt : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			Projectile.rotation += 0.3f;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.6f, 1f);
			if (Projectile.ai[0] == 1 || Projectile.owner != Main.myPlayer) {
				return;
			}
			int portal = ModContent.ProjectileType<AtlasPortal>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == portal && p.owner == Projectile.owner && Vector2.Distance(p.Center, Projectile.Center) < 24f && p.ModProjectile is AtlasPortal a) {
					Projectile exit = a.Partner();
					if (exit == null) {
						return;
					}
					Projectile.Center = exit.Center;
					NPC t = TargetingHelper.ClosestTarget(exit.Center, 900f);
					float speed = Projectile.velocity.Length();
					Projectile.velocity = t != null ? (t.Center - exit.Center).SafeNormalize(Vector2.UnitX) * speed : Projectile.velocity;
					Projectile.damage = (int)(Projectile.damage * 1.6f);
					Projectile.ai[0] = 1;
					Projectile.timeLeft = 120;
					Projectile.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.5f }, exit.Center);
					return;
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Projectile.ai[0] == 1 ? new Color(255, 240, 180, 140) : new Color(170, 210, 255, 140), 0.5f, 0.08f);
			return false;
		}
	}
}
