using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;

namespace NotOriginal.Common.Players
{
	/// <summary>Timed effects a spell card can put on its user. Each lasts while its timer is above 0.</summary>
	public enum CardFx
	{
		Jump, Haste, Fury, Frenzy, Focus, Ward, Evasion, Protection, Invincible, Thorns, Regen, Bulwark, Stoneskin,
		Strike, Precision, Mark, Lifesteal, ManaShield, LastStand, Absorb, CrystalSkin, FrostArmor, Hover, Glide,
		Magnet, GoldRush, Quiver, Summon, Berserk, Rocket, Counter, Climb, Ignite, Frostbite, Venom, Echo,
		DoubleJump, Steadfast, ManaFlow, Executioner, NoFall,
		Reflect, Phase, Hardening, SoulHarvest, GuardianAngel, DelayPain, Martyr, Reckoning, Materialize, LastResort,
		Trail, Starcaller, ManaLeech, Retribution, KeenEdge, Sunder, Vigor, Bubble, PocketBank, Workshop,
		Rally, SoulLink, Jinx, GlassArmor, Haunt, Cleave, Pierce, Velocity, Count
	}

	/// <summary>
	/// Spell card state: the shared cooldown (shown as <see cref="SpellCooldown"/>, cleared on death), every timed effect
	/// (shown together as <see cref="CardCharm"/>), and the last card used (for the Copy Card).
	/// </summary>
	public partial class CardPlayer : ModPlayer
	{
		public readonly int[] timer = new int[(int)CardFx.Count];
		public readonly int[] power = new int[(int)CardFx.Count];
		public int lastCard = -1, markTarget = -1, sanctuary, absorb, lifestealThisSecond, strikeHits, crystalHits, waypointTime;
		public Vector2 waypoint;

		public bool Has(CardFx fx) => timer[(int)fx] > 0;

		public void Give(CardFx fx, int ticks, int amount = 0) {
			timer[(int)fx] = Math.Max(timer[(int)fx], ticks);
			power[(int)fx] = amount;
			int longest = 0;
			foreach (int t in timer) {
				longest = Math.Max(longest, t);
			}
			Player.AddBuff(ModContent.BuffType<CardCharm>(), longest);
		}

		void End(CardFx fx) => timer[(int)fx] = 0;

		public override void OnRespawn() {
			delayed.Clear();
			painPool = 0f;
			// The shared cooldown resets on death.
			Player.ClearBuff(ModContent.BuffType<SpellCooldown>());
			Array.Clear(timer);
			absorb = 0;
		}

		public override void PostUpdateEquips() {
			for (int i = 0; i < timer.Length; i++) {
				if (timer[i] > 0) {
					timer[i]--;
				}
			}
			if (waypointTime > 0) {
				waypointTime--;
			}
			if (sanctuary > 0) {
				sanctuary--;
				Player.endurance += 0.3f;
				Player.lifeRegen += 8;
			}
			if (Main.GameUpdateCount % 60 == 0) {
				lifestealThisSecond = 0;
			}
			if (!Has(CardFx.Absorb)) {
				absorb = 0;
			}
			if (Has(CardFx.Jump)) Player.jumpSpeedBoost += 5.01f * power[(int)CardFx.Jump] / 100f;
			if (Has(CardFx.Haste)) Player.moveSpeed += power[(int)CardFx.Haste] / 100f;
			if (Has(CardFx.Fury)) Player.GetDamage(DamageClass.Generic) += power[(int)CardFx.Fury] / 100f;
			if (Has(CardFx.Frenzy)) Player.GetAttackSpeed(DamageClass.Generic) += power[(int)CardFx.Frenzy] / 100f;
			if (Has(CardFx.Focus)) Player.GetCritChance(DamageClass.Generic) += power[(int)CardFx.Focus];
			if (Has(CardFx.Ward)) Player.endurance += power[(int)CardFx.Ward] / 100f;
			if (Has(CardFx.Regen)) Player.lifeRegen += power[(int)CardFx.Regen] * 2;
			if (Has(CardFx.Bulwark)) Player.statDefense += power[(int)CardFx.Bulwark];
			if (Has(CardFx.Stoneskin)) {
				Player.statDefense += 25;
				Player.moveSpeed -= 0.3f;
				Player.noKnockback = true;
			}
			if (Has(CardFx.FrostArmor)) Player.statDefense += 10;
			if (Has(CardFx.Steadfast)) {
				Player.endurance += 0.1f;
				Player.noKnockback = true;
			}
			if (Has(CardFx.Berserk)) {
				Player.GetDamage(DamageClass.Generic) += 0.4f;
				Player.GetAttackSpeed(DamageClass.Generic) += 0.2f;
				Player.statDefense -= 20;
			}
			if (Has(CardFx.Hover)) {
				Player.gravity *= 0.1f;
				Player.maxFallSpeed = 1.5f;
			}
			if (Has(CardFx.Glide)) {
				Player.maxFallSpeed = 2f;
				Player.moveSpeed += 0.3f;
			}
			if (Has(CardFx.Magnet)) Player.treasureMagnet = true;
			if (Has(CardFx.Quiver)) Player.ammoCost75 = true;
			if (Has(CardFx.Summon)) Player.maxMinions += power[(int)CardFx.Summon];
			if (Has(CardFx.Rocket)) {
				Player.rocketBoots = Math.Max(Player.rocketBoots, 2);
				Player.rocketTimeMax = Math.Max(Player.rocketTimeMax, 14);
			}
			if (Has(CardFx.Climb)) Player.spikedBoots = 2;
			if (Has(CardFx.NoFall)) Player.noFallDmg = true;
			if (Has(CardFx.DoubleJump)) Player.GetJumpState(ExtraJump.CloudInABottle).Enable();
			UpdateMore();
			if (Has(CardFx.ManaFlow)) {
				Player.manaRegenBonus += 100;
				Player.manaCost -= 0.25f;
			}
		}

		// ------------------------------------------------------------------ hitting

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers) => Modify(target, ref modifiers);

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers) => Modify(target, ref modifiers);

		void Modify(NPC target, ref NPC.HitModifiers modifiers) {
			if (Has(CardFx.Strike) && strikeHits > 0) {
				modifiers.FlatBonusDamage += power[(int)CardFx.Strike];
				if (--strikeHits <= 0) {
					End(CardFx.Strike);
				}
			}
			if (Has(CardFx.Precision)) {
				modifiers.SetCrit();
			}
			if (Has(CardFx.Mark) && target.whoAmI == markTarget) {
				modifiers.SourceDamage *= 1.3f;
			}
			if (Has(CardFx.Executioner) && target.life < target.lifeMax / 4) {
				modifiers.SourceDamage *= 1.5f;
			}
			ModifyMore(target, ref modifiers);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			OnHitMore(target, hit, damageDone);
			if (Has(CardFx.Lifesteal) && lifestealThisSecond < 6) {
				lifestealThisSecond++;
				Player.Heal(1);
			}
			if (Has(CardFx.Ignite)) target.AddBuff(BuffID.OnFire3, 180);
			if (Has(CardFx.Frostbite)) target.AddBuff(ModContent.BuffType<Chilled>(), 120);
			if (Has(CardFx.Venom)) target.AddBuff(BuffID.Venom, 180);
			if (Has(CardFx.Echo) && Main.rand.NextBool(3) && target.active && target.life > 0) {
				Player.ApplyDamageToNPC(target, Math.Max(1, hit.Damage / 3), 0f, 0, false);
			}
			if (Has(CardFx.GoldRush) && target.life <= 0 && target.value > 0f && !target.SpawnedFromStatue && Player.whoAmI == Main.myPlayer) {
				int extra = (int)(target.value * 0.5f);
				int[] coins = Utils.CoinsSplit(extra);
				int[] types = { ItemID.CopperCoin, ItemID.SilverCoin, ItemID.GoldCoin, ItemID.PlatinumCoin };
				for (int i = 0; i < 4; i++) {
					if (coins[i] > 0) {
						Item.NewItem(Player.GetSource_OnHit(target), target.Hitbox, types[i], coins[i]);
					}
				}
			}
		}

		// ------------------------------------------------------------------ getting hit

		public override bool FreeDodge(Player.HurtInfo info) {
			if (Has(CardFx.Phase) && info.DamageSource.SourceNPCIndex >= 0 && info.DamageSource.SourceProjectileLocalIndex < 0) {
				return true;
			}
			if (Has(CardFx.Jinx) && info.DamageSource.SourceNPCIndex == jinxTarget && jinxTarget >= 0 && Main.rand.NextBool()) {
				Player.SetImmuneTimeForAllTypes(40);
				CombatText.NewText(Player.Hitbox, Color.MediumPurple, "Jinxed", true);
				return true;
			}
			if (Has(CardFx.Invincible)) {
				return true;
			}
			if (Has(CardFx.Evasion)) {
				End(CardFx.Evasion);
				Player.SetImmuneTimeForAllTypes(Player.longInvince ? 120 : 80);
				CombatText.NewText(Player.Hitbox, Color.LightSkyBlue, "Evaded", true);
				return true;
			}
			if (Has(CardFx.Counter)) {
				End(CardFx.Counter);
				Player.SetImmuneTimeForAllTypes(60);
				if (Player.whoAmI == Main.myPlayer) {
					Common.Utilities.W5.Burst(Player.GetSource_Misc("SpellCard"), Player.Center, 112f, power[(int)CardFx.Counter], 8f, Player.whoAmI, Common.Utilities.W5Style.Steel, DamageClass.Generic);
				}
				CombatText.NewText(Player.Hitbox, Color.Silver, "Countered", true);
				return true;
			}
			return false;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			HurtMore(ref modifiers);
			if (Has(CardFx.Protection)) {
				End(CardFx.Protection);
				modifiers.SetMaxDamage(1);
				return;
			}
			if (Has(CardFx.CrystalSkin) && crystalHits > 0) {
				modifiers.FinalDamage *= 0.5f;
				if (--crystalHits <= 0) {
					End(CardFx.CrystalSkin);
				}
			}
			if (Has(CardFx.Absorb) || Has(CardFx.ManaShield)) {
				modifiers.ModifyHurtInfo += (ref Player.HurtInfo info) => {
					if (Has(CardFx.Absorb) && absorb > 0) {
						int taken = Math.Min(absorb, info.Damage);
						absorb -= taken;
						info.Damage -= taken;
						if (absorb <= 0) {
							End(CardFx.Absorb);
						}
					}
					if (Has(CardFx.ManaShield) && info.Damage > 1) {
						int half = info.Damage / 2;
						int paid = Math.Min(half, Player.statMana);
						Player.statMana -= paid;
						info.Damage -= paid;
					}
					info.Damage = Math.Max(1, info.Damage);
				};
			}
		}

		public override void OnHurt(Player.HurtInfo info) => OnHurtMore(info);

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (Has(CardFx.Thorns) && Player.whoAmI == Main.myPlayer) {
				Player.ApplyDamageToNPC(npc, hurtInfo.Damage, 4f, npc.Center.X > Player.Center.X ? 1 : -1, false);
			}
			if (Has(CardFx.FrostArmor)) {
				npc.AddBuff(ModContent.BuffType<Chilled>(), 180);
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (Has(CardFx.LastStand)) {
				End(CardFx.LastStand);
				Player.statLife = 1;
				Player.SetImmuneTimeForAllTypes(120);
				CombatText.NewText(Player.Hitbox, Color.OrangeRed, "Last Stand", true);
				return false;
			}
			return true;
		}
	}
}
