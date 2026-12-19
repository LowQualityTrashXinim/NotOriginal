using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Bouncing skulls (3 bounces). A kill spawns a homing skull (ai[0] = 1) that lasts 3 s.</summary>
	public class NecromancersPrimer : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(32, 8, 24, ModContent.ProjectileType<RattleSkull>(), 8f, ItemRarityID.Green, Item.sellPrice(gold: 1, silver: 20), SoundID.Item8, false);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CursedMarrow>(6).AddIngredient(ItemID.Bone, 40).AddIngredient(ItemID.Book).AddTile(TileID.Bookcases).Register();
		}
	}

	public class RattleSkull : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.BookOfSkullsSkull;

		public override void SetStaticDefaults() => Main.projFrames[Type] = 3;

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			if (Projectile.ai[0] == 1f) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 600f);
				if (t != null) {
					Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 10f, 0.1f);
				}
				Projectile.alpha = 100;
			}
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.ToRotation() + (Projectile.spriteDirection < 0 ? MathHelper.Pi : 0f);
			if (++Projectile.frameCounter > 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Dust.NewDustPerfect(Projectile.Center, DustID.Bone, Vector2.Zero, 100, default, 0.7f).noGravity = true;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.localAI[0] > 3) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y;
			}
			SoundEngine.PlaySound(SoundID.DD2_SkeletonHurt with { Volume = 0.4f }, Projectile.Center);
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life <= 0 && Projectile.owner == Main.myPlayer) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, new Vector2(0, -4f), Type, Projectile.damage, 0f, Projectile.owner, 1f);
				p.penetrate = 1;
			}
		}
	}
}
