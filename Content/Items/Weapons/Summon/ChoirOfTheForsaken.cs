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
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class ChoirOfTheForsaken : W5MinionStaff
	{
		public override void SetDefaults() => Staff(260, ModContent.BuffType<ChoirBuff>(), ModContent.ProjectileType<ChoirAngel>(), ItemRarityID.Purple, Item.sellPrice(gold: 40));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ChoirBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ChoirAngel>();
	}

	/// <summary>
	/// Choir angel: sings a note at its target every 40 ticks. Every 3 s all your angels sing together:
	/// a hymn ring around the target that grows with the size of the choir.
	/// </summary>
	public class ChoirAngel : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ChoirBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 28;
			Projectile.height = 34;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 70f, 36f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 800f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.minionPos - 1) * 80f, -180f), 12f, 14f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 40 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 9f, ModContent.ProjectileType<ChoirNote>(), Projectile.damage, 1f);
				}
				// The hymn: led by the first angel (minionPos 0) on the shared beat.
				if (Projectile.owner == Main.myPlayer && Projectile.minionPos == 0 && Main.GameUpdateCount % 180 == 0) {
					int choir = owner.ownedProjectileCounts[Type];
					R2.Spawn(Projectile, target.Center, Vector2.Zero, ModContent.ProjectileType<HymnRing>(), Projectile.damage * (1 + choir / 2), 3f, 60f + choir * 25f);
					SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.2f }, target.Center);
				}
			}
			Lighting.AddLight(Projectile.Center, 0.8f, 0.75f, 0.6f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.7f);
	}

	public class ChoirNote : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 500f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 11f, 0.08f);
			}
			Projectile.rotation = (float)Math.Sin(Projectile.timeLeft * 0.3f) * 0.3f;
			Lighting.AddLight(Projectile.Center, 0.8f, 0.8f, 0.6f);
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 245, 200));
			return false;
		}
	}
}
