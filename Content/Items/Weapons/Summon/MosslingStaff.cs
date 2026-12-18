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
	public class MosslingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(26, ModContent.BuffType<MosslingBuff>(), ModContent.ProjectileType<MosslingMinion>(), ItemRarityID.Orange, Item.sellPrice(gold: 2));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class MosslingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MosslingMinion>();
	}

	/// <summary>Mossling: a poisonous chomper. Every fourth bite spits a moss glob that roots its target (heavy slow).</summary>
	public class MosslingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<MosslingBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 44f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 8f, 15f);
			}
			else if (Projectile.ai[1] % 50 < 18) {
				MoveTowards(target.Center, 14f, 4f);
			}
			else {
				MoveTowards(target.Center + new Vector2(0, -100f), 8f, 12f);
			}
			Projectile.rotation += Projectile.velocity.X * 0.04f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Poisoned, 120);
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 4 == 0) {
				R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 8f, ModContent.ProjectileType<MossGlob>(), Projectile.damage, 0f);
			}
		}
	}

	public class MossGlob : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 60;
		}

		public override void AI() => Projectile.rotation += 0.1f;

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.Slow, 180);
			target.AddBuff(BuffID.Poisoned, 240);
			for (int i = 0; i < 8; i++) {
				Dust.NewDustDirect(target.position, target.width, target.height, DustID.Grass);
			}
		}
	}
}
