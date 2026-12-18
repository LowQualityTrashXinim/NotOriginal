using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalProjectiles
{
	/// <summary>
	/// Wave 5 per-projectile flags for weapons that keep their ammo but add an effect (Woodpecker, Frostbore, Echo Chamber, Seven Years),
	/// and for the Errata Slip accessory. Flags are set on the owner's client, where hits are decided.
	/// </summary>
	public class Wave5GlobalProjectile : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public bool woodpecker;
		public bool frostbore;
		public int echoGeneration; // 0 = not from Echo Chamber, 1 = fired, 2+ = copies
		public bool sevenYears;
		public bool rewritten;
		private bool hitSomething;

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_ItemUse_WithAmmo use && use.Item != null) {
				int t = use.Item.type;
				woodpecker = t == ModContent.ItemType<WoodpeckerRepeater>();
				frostbore = t == ModContent.ItemType<FrostboreRifle>();
				echoGeneration = t == ModContent.ItemType<EchoChamber>() ? 1 : 0;
				sevenYears = t == ModContent.ItemType<SevenYears>();
			}
		}

		public override void AI(Projectile projectile) {
			if (frostbore && projectile.owner == Main.myPlayer && ++trailTimer % 5 == 0) {
				Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, ModContent.ProjectileType<FrostTrail>(),
					Math.Max(1, projectile.damage / 4), 0f, projectile.owner, projectile.identity);
			}
			// A Frostbore bullet that crosses another bullet's frozen trail is frostbitten: +35% damage, and it freezes what it hits.
			if (frostbore && !frostBoost && projectile.owner == Main.myPlayer && trailTimer % 2 == 0) {
				int trail = ModContent.ProjectileType<FrostTrail>();
				foreach (Projectile t in Main.ActiveProjectiles) {
					if (t.type == trail && t.owner == projectile.owner && (int)t.ai[0] != projectile.identity && t.Hitbox.Intersects(projectile.Hitbox)) {
						frostBoost = true;
						for (int k = 0; k < 10; k++) {
							Dust.NewDustPerfect(projectile.Center, DustID.IceTorch, Main.rand.NextVector2Circular(3f, 3f), 100, default, 1.4f).noGravity = true;
						}
						break;
					}
				}
			}
			if (frostBoost && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(projectile.Center, DustID.IceTorch, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			}
		}

		public bool frostBoost;
		public int kaleidoVolley;
		/// <summary>Bellmouth Blunderbuss: where this pellet was fired (zero if not from the blunderbuss).</summary>
		public Vector2 pointBlankFrom;

		private int trailTimer;

		public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers) {
			if (frostBoost) {
				modifiers.SourceDamage *= 1.35f;
			}
			if (pointBlankFrom != Vector2.Zero && Vector2.Distance(pointBlankFrom, target.Hitbox.ClosestPointInRect(pointBlankFrom)) < 140f) {
				modifiers.SourceDamage *= 1.5f;
			}
			if (!woodpecker) {
				return;
			}
			Wave5Player p = Main.player[projectile.owner].GetModPlayer<Wave5Player>();
			if (p.woodpeckerTarget == target.whoAmI) {
				p.woodpeckerStacks = Math.Min(5, p.woodpeckerStacks + 1);
			}
			else {
				p.woodpeckerTarget = target.whoAmI;
				p.woodpeckerStacks = 0;
			}
			modifiers.FlatBonusDamage += 2 * p.woodpeckerStacks;
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone) {
			hitSomething = true;
			if (frostBoost) {
				target.AddBuff(BuffID.Frostburn2, 180);
				target.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
			// Kaleidoscope: all three bullets of one volley on the same enemy burst into a prism.
			if (kaleidoVolley > 0 && projectile.owner == Main.myPlayer) {
				ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
				if (r.kaleidoId != kaleidoVolley) {
					r.kaleidoId = kaleidoVolley;
					r.kaleidoHits = 0;
				}
				if (++r.kaleidoHits >= 3) {
					r.kaleidoHits = 0;
					r.kaleidoId = -1;
					W5.Burst(projectile.GetSource_FromThis(), target.Center, 90f, projectile.damage * 3, 3f, projectile.owner, W5Style.Light, DamageClass.Ranged);
					for (int k = 0; k < 18; k++) {
						Dust.NewDustPerfect(target.Center, DustID.RainbowMk2, Main.rand.NextVector2CircularEdge(6f, 6f), 0, Main.hslToRgb(k / 18f, 1f, 0.7f), 1.2f).noGravity = true;
					}
				}
			}
			if (echoGeneration > 0 && echoGeneration < 3 && target.life <= 0 && projectile.owner == Main.myPlayer) {
				NPC next = W5.ClosestExcept(target.Center, 600f, target.whoAmI);
				if (next != null) {
					float speed = Math.Max(10f, projectile.velocity.Length());
					Projectile copy = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), target.Center,
						(next.Center - target.Center).SafeNormalize(Vector2.UnitX) * speed, projectile.type, projectile.damage, projectile.knockBack, projectile.owner);
					copy.GetGlobalProjectile<Wave5GlobalProjectile>().echoGeneration = echoGeneration + 1;
					for (int i = 0; i < 10; i++) {
						Dust.NewDustPerfect(target.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(4f, 4f), 100, default, 1.2f).noGravity = true;
					}
				}
			}
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity) {
			if (sevenYears && projectile.owner == Main.myPlayer) {
				sevenYears = false;
				for (int i = 0; i < 3; i++) {
					Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center - oldVelocity.SafeNormalize(Vector2.Zero) * 4f,
						-oldVelocity.SafeNormalize(Vector2.UnitY).RotatedByRandom(1.1f) * 9f, ModContent.ProjectileType<SeekerShard>(),
						Math.Max(1, projectile.damage / 2), 1f, projectile.owner);
				}
				SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.3f }, projectile.Center);
			}
			return true;
		}

		public override void OnKill(Projectile projectile, int timeLeft) {
			if (projectile.owner != Main.myPlayer || timeLeft > 1 || hitSomething || rewritten || !projectile.friendly || projectile.damage <= 0) {
				return;
			}
			Player owner = Main.player[projectile.owner];
			Wave5Player w5 = owner.GetModPlayer<Wave5Player>();
			if (!w5.errata || w5.errataCooldown > 0 || !Rewritable(projectile)) {
				return;
			}
			NPC target = TargetingHelper.ClosestTarget(owner.Center, 800f, true);
			if (target == null) {
				return;
			}
			w5.errataCooldown = 10;
			float speed = Math.Clamp(projectile.velocity.Length(), 8f, 20f);
			Projectile p = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), owner.Center, (target.Center - owner.Center).SafeNormalize(Vector2.UnitX) * speed,
				projectile.type, projectile.damage, projectile.knockBack, projectile.owner);
			p.GetGlobalProjectile<Wave5GlobalProjectile>().rewritten = true;
			for (int i = 0; i < 6; i++) {
				Dust.NewDustPerfect(owner.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(2f, 2f), 100, default, 1f).noGravity = true;
			}
		}

		/// <summary>Only plain shots are rewritten: no minions, held weapons, whips, yoyos, boomerangs, or this wave's effect projectiles.</summary>
		private static bool Rewritable(Projectile p) {
			if (p.minion || p.sentry || p.IsMinionOrSentryRelated || ProjectileID.Sets.IsAWhip[p.type] || p.aiStyle == ProjAIStyleID.Yoyo
				|| p.aiStyle == ProjAIStyleID.Boomerang || p.aiStyle == ProjAIStyleID.Spear || p.aiStyle == ProjAIStyleID.ShortSword
				|| p.aiStyle == ProjAIStyleID.HeldProjectile || Main.projPet[p.type] || p.npcProj || p.trap || Wave5Player.IsEffectProjectile(p)) {
				return false;
			}
			if (p.velocity.LengthSquared() < 4f) {
				return false; // zones, puddles, trails and other stationary effects
			}
			ModProjectile mp = p.ModProjectile;
			if (mp == null || mp.Mod.Name != "NotOriginal") {
				return true;
			}
			return mp is not (PixieMote or MeteorMaul or StormShard or LeviathanHarpoonProj or HangingIcicle or CometShot or SandGrain)
				&& !mp.GetType().Name.StartsWith("W5");
		}
	}
}
