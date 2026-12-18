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
	public class BurrowlingStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(12, ModContent.BuffType<BurrowlingBuff>(), ModContent.ProjectileType<BurrowlingMinion>(), ItemRarityID.Blue, Item.sellPrice(silver: 60));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Loamhide>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class BurrowlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<BurrowlingMinion>();
	}

	/// <summary>Burrowling Staff: a mole that waits underground and bursts up beneath enemies, flinging dirt clods.</summary>
	public class BurrowlingMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<BurrowlingBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			NPC target = FindTarget(owner, 500f);
			Projectile.ai[1]++;
			int cycle = (int)Projectile.ai[1] % 70;
			if (target == null) {
				Vector2 idle = owner.Bottom + new Vector2((16 + Projectile.minionPos * 24) * -owner.direction, -10f);
				MoveTowards(idle, 8f, 10f);
				KeepTidy(owner, idle);
			}
			else if (cycle == 0) {
				Projectile.Center = target.Bottom + new Vector2(Main.rand.NextFloat(-10, 10), 30f);
				Projectile.velocity = new Vector2(0, -9f);
				for (int i = 0; i < 8; i++) {
					Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt, 0, -3f);
				}
				if (Projectile.owner == Main.myPlayer) {
					for (int i = -1; i <= 1; i++) {
						R2.Spawn(Projectile, Projectile.Center, new Vector2(i * 3f, -7f), ModContent.ProjectileType<DirtClod>(), Projectile.damage / 2, 2f);
					}
				}
			}
			else {
				Projectile.velocity.Y += 0.35f;
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.spriteDirection = owner.direction;
		}
	}

	public class DirtClod : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 90;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += 0.2f;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 3; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Dirt);
			}
		}
	}
}
