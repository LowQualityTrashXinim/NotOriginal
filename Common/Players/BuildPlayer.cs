using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Turns the worn build accessories (<see cref="BuildAccessory"/>) into stats. Most numbers go straight into
	/// <see cref="PlayerStatsHandle"/>; the parts it has no field for (execute, phase dodge) are done here.
	/// </summary>
	public class BuildPlayer : ModPlayer
	{
		readonly int[] tier = new int[6];

		/// <summary>Phantom: ticks of phase left after a dodge (invisible, next hit is stronger).</summary>
		public int phase;
		int phaseCooldown;

		public int TierOf(BuildLine line) => tier[(int)line];

		public void Offer(BuildLine line, int t) {
			if (t > tier[(int)line]) tier[(int)line] = t;
		}

		public override void ResetEffects() {
			Array.Clear(tier);
		}

		static float Pick(int t, float a, float b, float c) => t switch { 1 => a, 2 => b, 3 => c, _ => 0f };

		public override void PostUpdateEquips() {
			PlayerStatsHandle s = Player.ModPlayerStats();

			int t = TierOf(BuildLine.Precision);
			if (t > 0) {
				Player.GetCritChance(DamageClass.Generic) -= Pick(t, 5f, 8f, 10f);
				s.UpdateCritDamage += Pick(t, 0.4f, 0.7f, 1.1f);
			}

			t = TierOf(BuildLine.Steady);
			if (t > 0) {
				s.AlwaysCritValue -= 1;
				float crit = Math.Max(0f, Player.GetTotalCritChance(Player.HeldItem.damage > 0 ? Player.HeldItem.DamageType : DamageClass.Generic));
				s.NonCriticalDamage += Pick(t, 0.15f, 0.22f, 0.30f) + crit / 100f * Pick(t, 0.25f, 0.4f, 0.6f);
			}

			// HitCountIgnore is never reset by PlayerStatsHandle, so it is set (not added) every tick.
			t = TierOf(BuildLine.Opener);
			s.HitCountIgnore = t > 0 ? t - 1 : 0;
			if (t > 0) {
				s.UpdateFullHPDamage += Pick(t, 0.6f, 1.0f, 1.5f);
			}

			t = TierOf(BuildLine.Bramble);
			if (t > 0) {
				s.UpdateThorn += Pick(t, 0.5f, 0.9f, 1.5f);
				s.ThornAoE.Flat += Pick(t, 0f, 160f, 256f);
			}

			t = TierOf(BuildLine.Phantom);
			if (t > 0) {
				s.Iframe += Pick(t, 0.1f, 0.2f, 0.3f);
			}
		}

		public override void PostUpdate() {
			if (phaseCooldown > 0) phaseCooldown--;
			if (phase > 0) {
				phase--;
				Player.ModPlayerStats().Hide = true;
				Player.aggro -= 2000;
				if (Main.rand.NextBool(3)) {
					Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.WhiteTorch, 0f, -1f, 150, default, 0.8f);
					d.noGravity = true;
				}
			}
		}

		public override bool FreeDodge(Player.HurtInfo info) {
			int t = TierOf(BuildLine.Phantom);
			if (t == 0 || !info.Dodgeable || phaseCooldown > 0 || Main.rand.NextFloat() >= Pick(t, 0.06f, 0.10f, 0.14f)) {
				return false;
			}
			phase = (int)Pick(t, 60, 90, 120);
			phaseCooldown = 30;
			Player.immune = true;
			Player.AddImmuneTime(info.CooldownCounter, 40);
			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.4f, Volume = 0.6f }, Player.Center);
			for (int i = 0; i < 24; i++) {
				Dust d = Dust.NewDustPerfect(Player.Center, DustID.WhiteTorch, Main.rand.NextVector2CircularEdge(4f, 4f), 120, default, 1.3f);
				d.noGravity = true;
			}
			CombatText.NewText(Player.Hitbox, new Color(200, 220, 255), Terraria.Localization.Language.GetTextValue("Mods.NotOriginal.Build.Phased"));
			return true;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			// Phantom: the first hit out of phase.
			int t = TierOf(BuildLine.Phantom);
			if (phase > 0 && t > 0) {
				modifiers.SourceDamage += Pick(t, 0.5f, 0.75f, 1.0f);
				phase = 0;
			}

			// Opener III: the very first hit on an enemy always crits.
			if (TierOf(BuildLine.Opener) == 3 && TierOf(BuildLine.Steady) == 0 && target.TryGetGlobalNPC(out RoguelikeGlobalNPC g) && g.HitCount == 0) {
				modifiers.SetCrit();
			}

			// Precision III: crits on healthy enemies hit even harder.
			if (TierOf(BuildLine.Precision) == 3 && target.life > target.lifeMax * 0.8f) {
				modifiers.CritDamage += 0.3f;
			}

			t = TierOf(BuildLine.Executioner);
			if (t > 0) {
				if (target.life < target.lifeMax / 2) {
					modifiers.SourceDamage += Pick(t, 0.10f, 0.15f, 0.20f);
				}
				if (t == 3 && target.boss && target.life < target.lifeMax / 5) {
					modifiers.SourceDamage += 0.15f;
				}
				bool executable = !target.boss && !NPCID.Sets.ShouldBeCountedAsBoss[target.type] && target.realLife < 0 && !target.immortal;
				if (executable && target.life < target.lifeMax * Pick(t, 0.08f, 0.12f, 0.15f)) {
					modifiers.SetInstantKill();
				}
			}
		}

		public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo) {
			// Bramble III: thorns reach the enemy that fired the shot.
			if (TierOf(BuildLine.Bramble) < 3 || !proj.TryGetGlobalProjectile(out RoguelikeGlobalProjectile g) || !g.IsFromNPC) {
				return;
			}
			if (g.NPC_WhoAmI < 0 || g.NPC_WhoAmI >= Main.maxNPCs) return;
			NPC shooter = Main.npc[g.NPC_WhoAmI];
			if (!shooter.active || shooter.friendly || shooter.dontTakeDamage) return;
			NPC.HitInfo hit = new NPC.HitInfo { Damage = Math.Max(1, hurtInfo.Damage), Crit = false, DamageType = DamageClass.Default, HitDirection = shooter.Center.X > Player.Center.X ? 1 : -1 };
			Player.StrikeNPCDirect(shooter, hit);
			for (int i = 0; i < 8; i++) {
				Dust.NewDustPerfect(shooter.Center, DustID.JungleGrass, Main.rand.NextVector2Circular(3f, 3f));
			}
		}
	}
}
