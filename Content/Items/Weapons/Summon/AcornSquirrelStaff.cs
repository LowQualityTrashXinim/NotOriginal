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
	/// <summary>Squirrel minion; keeps 8 tiles from its target and lobs acorns (gravity, one bounce) every 40 ticks.</summary>
	public class AcornSquirrelStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(7, ModContent.BuffType<SquirrelBuff>(), ModContent.ProjectileType<FlyingSquirrel>(), ItemRarityID.White, Item.sellPrice(silver: 20));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class SquirrelBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<FlyingSquirrel>();
	}

	/// <summary>
	/// Squirrel minion that lobs acorns from about 8 tiles away, every 40 ticks.
	/// It only picks enemies it (or you) can see. If it loses sight of its target, it flies to the nearest open air with a clear
	/// throw (searching up to 30 tiles round the target); if there's none, it gives up for 1.5 s and flies back to you.
	/// A target you command (right-click with the staff) is chased even through walls, and pelted with acorns that pass
	/// through tiles if there's no clear spot.
	/// </summary>
	public class FlyingSquirrel : W7Minion
	{
		private const float SearchRadius = 30 * 16f;
		private Vector2? spot;
		private int searchTimer;
		private int giveUp;
		private bool commanded;

		protected override int BuffType => ModContent.BuffType<SquirrelBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 20;
		}

		public override bool? CanDamage() => false;

		protected override NPC PickTarget(Player owner) {
			commanded = false;
			if (owner.HasMinionAttackTargetNPC) {
				NPC n = Main.npc[owner.MinionAttackTargetNPC];
				if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < Range * 1.5f) {
					commanded = true;
					return n;
				}
			}
			if (giveUp > 0) {
				giveUp--;
				return null;
			}
			NPC best = null;
			float bestDist = Range;
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy() || owner.Distance(Projectile.Center) > Range) {
					continue;
				}
				float d = n.Distance(Projectile.Center);
				if (d < bestDist && (W7.Sees(Projectile.Center, n.Center) || W7.Sees(owner.Center, n.Center))) {
					bestDist = d;
					best = n;
				}
			}
			return best;
		}

		protected override void Attack(Player owner, NPC target) {
			Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
			bool sees = W7.Sees(Projectile.Center, target.Center);
			if (sees) {
				spot = null;
				// The usual perch beside and above the target, if it's open and has a clear throw; otherwise hold position.
				Vector2 perch = target.Center + new Vector2(Math.Sign(Projectile.Center.X - target.Center.X) * 130f, -70f);
				if (!Collision.SolidCollision(perch - new Vector2(12f), 24, 24) && W7.Sees(perch, target.Center)) {
					MoveTowards(perch, 9f, 15f);
				}
				else {
					Projectile.velocity *= 0.9f;
				}
				Throw(target, false);
				return;
			}
			if (--searchTimer <= 0) {
				searchTimer = 20;
				spot = W7.FindFiringSpot(target.Center, Projectile.Center, SearchRadius);
			}
			if (spot is Vector2 to) {
				MoveTowards(to, 11f, 12f);
			}
			else if (commanded) {
				// Ordered to attack something walled in: go right up to it and throw anyway.
				MoveTowards(target.Center - new Vector2(0, 48f), 11f, 12f);
				Throw(target, true);
			}
			else {
				giveUp = 90;
			}
		}

		private void Throw(NPC target, bool throughWalls) {
			if (Timer < 40) {
				return;
			}
			Timer = 0;
			Vector2 to = target.Center - Projectile.Center;
			Projectile acorn = Fire(new Vector2(to.X / 30f, to.Y / 30f - 4.5f), ModContent.ProjectileType<LobbedAcorn>());
			if (acorn != null && throughWalls) {
				acorn.tileCollide = false;
			}
		}
	}

	public class LobbedAcorn : ModProjectile
	{
		public override string Texture => "Terraria/Images/Item_" + ItemID.Acorn;

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += 0.2f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 1) {
				return true;
			}
			Projectile.velocity.Y = -oldVelocity.Y * 0.5f;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.velocity = new Vector2(-Projectile.velocity.X * 0.5f, -4f);
	}
}
