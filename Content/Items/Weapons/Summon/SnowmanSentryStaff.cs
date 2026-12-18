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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Ground sentry; throws a snowball every 30 ticks (chills); every 4th is big (2x scale, ice burst).</summary>
	public class SnowmanSentryStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(46, ModContent.ProjectileType<SnowmanSentry>(), ItemRarityID.LightPurple, Item.sellPrice(gold: 5));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SnowmanSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.friendly = false;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Settle();
			NPC t = SentryTarget(640f);
			if (t == null) {
				return;
			}
			Projectile.spriteDirection = t.Center.X > Projectile.Center.X ? 1 : -1;
			if (++Projectile.ai[0] >= 30 && Projectile.owner == Main.myPlayer) {
				Projectile.ai[0] = 0;
				bool big = ++Projectile.ai[1] % 4 == 0;
				Vector2 to = t.Center - Projectile.Top;
				Projectile s = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Top, new Vector2(to.X / 28f, to.Y / 28f - 4f), ModContent.ProjectileType<SnowmanBall>(),
					big ? Projectile.damage * 2 : Projectile.damage, 2f, Projectile.owner, big ? 1f : 0f);
				s.DamageType = DamageClass.Summon;
			}
		}
	}

	public class SnowmanBall : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.SnowBallFriendly;

		public override void SetStaticDefaults() => ProjectileID.Sets.SentryShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			if (Projectile.ai[0] == 1f) {
				Projectile.scale = 2f;
			}
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.28f, 12f);
			Projectile.rotation += 0.15f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => W5.ApplyStyleDebuff(target, W5Style.Ice);

		public override void OnKill(int timeLeft) {
			if (Projectile.ai[0] == 1f && Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 3f, Projectile.owner, W5Style.Ice, DamageClass.Summon);
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Snow);
			}
		}
	}
}
