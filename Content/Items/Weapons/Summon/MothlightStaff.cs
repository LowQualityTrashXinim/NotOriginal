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

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class MothlightStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(110, ModContent.BuffType<MothBuff>(), ModContent.ProjectileType<MothMinion>(), ItemRarityID.Cyan, Item.sellPrice(gold: 12));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MothBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MothMinion>();
	}

	/// <summary>Mothlight moth: every 3 s it changes between a sun moth (sheds scales at its target) and an eclipse moth (dives through it).</summary>
	public class MothMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<MothBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 22;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		private bool Eclipse => (Projectile.ai[1] + Projectile.minionPos * 90) % 360 >= 180;

		public override bool MinionContactDamage() => Eclipse;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 700f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 10f, 15f);
			}
			else if (Eclipse) {
				MoveTowards(target.Center + (Projectile.ai[1] * 0.1f).ToRotationVector2() * 30f, 16f, 6f);
			}
			else {
				MoveTowards(target.Center + (Projectile.ai[1] * 0.04f + Projectile.minionPos).ToRotationVector2() * 160f, 12f, 12f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 24 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f, ModContent.ProjectileType<MothScale>(), Projectile.damage, 1f);
				}
			}
			Projectile.frame = (int)(Projectile.ai[1] / 5) % 2;
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, Eclipse ? new Vector3(0.4f, 0.2f, 0.7f) : new Vector3(0.8f, 0.6f, 0.3f));
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.ShadowFlame, 120);

		public override Color? GetAlpha(Color lightColor) => Eclipse ? Color.Lerp(lightColor, new Color(150, 110, 230), 0.5f) : Color.Lerp(lightColor, new Color(255, 220, 150), 0.4f);
	}

	public class MothScale : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 80;
		}

		public override void AI() {
			Projectile.rotation += 0.25f;
			Lighting.AddLight(Projectile.Center, 0.7f, 0.55f, 0.2f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 120);
	}
}
