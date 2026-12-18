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
	public class EmberBatStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(20, ModContent.BuffType<EmberBatBuff>(), ModContent.ProjectileType<EmberBat>(), ItemRarityID.Orange, Item.sellPrice(gold: 2));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class EmberBatBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<EmberBat>();
	}

	/// <summary>Ember Bat: flits around its target in tight loops and sets it on fire.</summary>
	public class EmberBat : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<EmberBatBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 14;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 40f, 22f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle + new Vector2(0, (float)Math.Sin(Projectile.ai[1] * 0.1f) * 8f), 9f, 14f);
			}
			else {
				float angle = Projectile.ai[1] * 0.15f + Projectile.minionPos * 2.1f;
				float radius = 20f + 30f * (float)Math.Abs(Math.Sin(Projectile.ai[1] * 0.05f + Projectile.minionPos));
				MoveTowards(target.Center + angle.ToRotationVector2() * radius, 14f, 6f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 4) % 3;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);
	}
}
