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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class SquiresBanner : W5MinionStaff
	{
		public override void SetDefaults() => Staff(40, ModContent.BuffType<SquireBuff>(), ModContent.ProjectileType<SquireMinion>(), ItemRarityID.LightRed, Item.sellPrice(gold: 3));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ValorShard>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class SquireBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<SquireMinion>();
	}

	/// <summary>Squire: charges with a lance. When you hit an enemy yourself, your squires rally: they all charge that enemy at once, harder.</summary>
	public class SquireMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<SquireBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 30f, 32f);
			KeepTidy(owner, idle);
			Wave6WeaponPlayer w = owner.GetModPlayer<Wave6WeaponPlayer>();
			NPC rally = w.squireRallyTime > 0 && Main.npc[w.squireRallyTarget].CanBeChasedBy() ? Main.npc[w.squireRallyTarget] : null;
			NPC target = rally ?? FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 9f, 15f);
			}
			else if (rally != null || Projectile.ai[1] % 60 < 20) {
				MoveTowards(target.Center, rally != null ? 20f : 17f, 3f);
				if (Projectile.owner == Main.myPlayer && Projectile.ai[1] % 20 == 0) {
					R2.Spawn(Projectile, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 6f, ModContent.ProjectileType<SquireLance>(),
						rally != null ? (int)(Projectile.damage * 1.5f) : Projectile.damage, 3f, Projectile.whoAmI);
				}
			}
			else {
				MoveTowards(target.Center + new Vector2((Projectile.Center.X < target.Center.X ? -1 : 1) * 160f, -40f), 10f, 12f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			if (rally != null && Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GoldFlame, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}
	}

	/// <summary>A short lance thrust that follows its squire (ai[0] = squire index) for a moment.</summary>
	public class SquireLance : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 40;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 12;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile squire = Main.projectile[(int)Projectile.ai[0]];
			Vector2 dir = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			float reach = 18f + (12 - Projectile.timeLeft) * 2f;
			Projectile.Center = (squire.active ? squire.Center : Projectile.Center) + dir * reach;
			Projectile.rotation = dir.ToRotation();
			Projectile.Opacity = Projectile.timeLeft / 12f;
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(220, 230, 255));
			return false;
		}
	}
}
