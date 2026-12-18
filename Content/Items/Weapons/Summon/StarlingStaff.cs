using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class StarlingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(80, ModContent.BuffType<StarlingBuff>(), ModContent.ProjectileType<StarlingMinion>(), ItemRarityID.Yellow, Item.sellPrice(gold: 9));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarlitPlume>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class StarlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<StarlingMinion>();
	}

	/// <summary>Comet Tail stardust: hits each enemy it touches once, then fades.</summary>
	public class CometDust : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Generic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity *= 0.9f;
			Projectile.Opacity = Projectile.timeLeft / 30f;
			Projectile.rotation += 0.15f;
			Lighting.AddLight(Projectile.Center, 0.4f * Projectile.Opacity, 0.35f * Projectile.Opacity, 0.15f * Projectile.Opacity);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White * Projectile.Opacity;
	}

	/// <summary>Starling: loops through enemies, leaving a trail of stardust.</summary>
	public class StarlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<StarlingBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 650f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else {
				float angle = Projectile.ai[1] * 0.08f + Projectile.minionPos;
				MoveTowards(target.Center + angle.ToRotationVector2() * 90f, 15f, 10f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 8 == 0) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<CometDust>(),
						Projectile.damage / 3, 0f, Projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 5) % 2;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.5f, 0.2f);
		}
	}
}
