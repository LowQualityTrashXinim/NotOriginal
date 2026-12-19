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
	public class OwletStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(12, ModContent.BuffType<OwletBuff>(), ModContent.ProjectileType<OwletMinion>(), ItemRarityID.Blue, Item.sellPrice(silver: 40));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersIris>(6).AddIngredient(ItemID.Feather, 3).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class OwletBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<OwletMinion>();
	}

	/// <summary>Owlet Staff: an owl that swoops at enemies in wide arcs.</summary>
	public class OwletMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<OwletBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 550f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 500 ? 12f : 6f, 20f);
			}
			else {
				// Swoop: aim past the target, curving sideways.
				float side = (float)Math.Sin(Projectile.ai[1] * 0.06f) * 90f;
				Vector2 perp = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
				MoveTowards(target.Center + perp * side, 11f, 9f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.frame = (int)(Projectile.ai[1] / 6) % 2;
		}
	}
}
