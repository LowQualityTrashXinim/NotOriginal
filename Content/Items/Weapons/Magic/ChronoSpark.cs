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
	/// <summary>Bolts fly out, then rewind back along their path, hitting again at double damage and slowing.</summary>
	public class ChronoSpark : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(56, 10, 18, ModContent.ProjectileType<ChronoBolt>(), 11f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item9);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Chrono Spark bolt: flies out for 30 ticks, then rewinds back along its own path at double damage.</summary>
	public class ChronoBolt : ModProjectile
	{
		private readonly List<Vector2> path = new();

		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 62;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		private bool Rewinding => Projectile.localAI[0] >= 30;

		public override bool ShouldUpdatePosition() => !Rewinding;

		public override void AI() {
			Projectile.localAI[0]++;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.15f);
			if (!Rewinding) {
				path.Add(Projectile.Center);
				return;
			}
			if (Projectile.localAI[0] == 30) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.4f, Volume = 0.6f }, Projectile.Center);
				for (int i = 0; i < Projectile.localNPCImmunity.Length; i++) {
					Projectile.localNPCImmunity[i] = 0; // may hit the same enemies again on the way back
				}
			}
			if (path.Count == 0) {
				Projectile.Kill();
				return;
			}
			Vector2 next = path[^1];
			path.RemoveAt(path.Count - 1);
			Projectile.velocity = next - Projectile.Center;
			Projectile.Center = next;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Rewinding) {
				modifiers.SourceDamage *= 2f;
				target.AddBuff(BuffID.Slow, 120);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = Rewinding ? new Color(150, 220, 255, 120) : new Color(255, 210, 120, 120);
			DrawHelper.DrawTrailAndSelf(Projectile, c, 0.5f, 0.1f);
			return false;
		}
	}
}
