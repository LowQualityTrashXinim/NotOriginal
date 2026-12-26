using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Buffs.Edge;

namespace NotOriginal.Common.Edge
{
	/// <summary>
	/// The Edge rule and the changed debuffs of Living On Edge.
	/// Above the Edge (half life) nothing heals you except landing hits. Below it you deal up to 30% more damage, take 15%
	/// more, and heal normally. A hit taken above the Edge can't kill you (once every 10 seconds).
	/// </summary>
	public class EdgePlayer : ModPlayer
	{
		const int GuardCooldown = 600;
		const int HitMemory = 90;
		/// <summary>Share of max life regained per second while landing hits above the Edge, whatever the weapon's speed.</summary>
		const float RegainPerSecond = 0.02f;

		public int EdgeLife => Math.Max(1, Player.statLifeMax2 / 2);
		public bool Above => Player.statLife >= EdgeLife;
		public int guard;

		int lastLife, hitTimer, lifeBeforeHurt, chilledFor, frozenRest, stillFor, sayRest;
		uint hurtTick;
		float regain;
		bool resync = true;

		/// <summary>Debuffs that pile on: each one makes you take 4% more damage, up to 20%.</summary>
		static readonly int[] Harmful = {
			BuffID.Poisoned, BuffID.Venom, BuffID.OnFire, BuffID.OnFire3, BuffID.Frostburn, BuffID.Frostburn2, BuffID.CursedInferno,
			BuffID.ShadowFlame, BuffID.Ichor, BuffID.BrokenArmor, BuffID.Bleeding, BuffID.Weak, BuffID.Slow, BuffID.Chilled,
			BuffID.Confused, BuffID.Darkness, BuffID.Blackout, BuffID.Electrified, BuffID.Cursed, BuffID.Silenced, BuffID.WitheredArmor,
			BuffID.WitheredWeapon, BuffID.Rabies, BuffID.MoonLeech, BuffID.Obstructed,
		};

		public override void OnEnterWorld() {
			resync = true;
			if (EdgeSystem.Active) Main.NewText(Language.GetTextValue("Mods.NotOriginal.Edge.Enter"), new Color(255, 120, 100));
		}

		public override void OnRespawn() => resync = true;

		// ------------------------------------------------------------------ the Edge

		public override void PostUpdateEquips() {
			// Overheal would step around the rule. (Runs before AegisPlayer's own PostUpdateEquips.)
			if (EdgeSystem.Active) Player.GetModPlayer<AegisPlayer>().overhealCap = 0;
		}

		public override void PostUpdateMiscEffects() {
			if (!EdgeSystem.Active || Above) return;
			Player.GetDamage(DamageClass.Generic) += 0.3f * (1f - Player.statLife / (float)EdgeLife);
		}

		public override void PostUpdate() {
			if (guard > 0) guard--;
			if (hitTimer > 0) hitTimer--;
			if (sayRest > 0) sayRest--;
			if (!EdgeSystem.Active || resync || Player.dead) {
				resync = Player.dead;
				lastLife = Player.statLife;
				return;
			}
			int edge = EdgeLife;
			// Anything that raised life past the Edge this tick (potions, regeneration, hearts, life steal) is taken back.
			if (Player.statLife > lastLife && Player.statLife > edge) Player.statLife = Math.Min(Player.statLife, Math.Max(lastLife, edge));
			if (hitTimer > 0 && Player.statLife >= edge && Player.statLife < Player.statLifeMax2 && !Player.HasBuff<Shaken>()) {
				regain += Player.statLifeMax2 * RegainPerSecond / 60f;
				int whole = (int)regain;
				regain -= whole;
				Player.statLife = Math.Min(Player.statLifeMax2, Player.statLife + whole);
			}
			lastLife = Player.statLife;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.lifeMax > 5 && !target.immortal && !target.friendly && !target.CountsAsACritter && !target.SpawnedFromStatue) hitTimer = HitMemory;
		}

		/// <summary>True (and says why) if a healing potion would do nothing right now.</summary>
		public bool PotionBlocked() {
			if (!EdgeSystem.Active || !Above) return false;
			if (Player.whoAmI == Main.myPlayer && sayRest <= 0) {
				sayRest = 60;
				CombatText.NewText(Player.Hitbox, new Color(255, 150, 120), Language.GetTextValue("Mods.NotOriginal.Edge.NoPotion"));
			}
			return true;
		}

		public override bool ModifyNurseHeal(NPC nurse, ref int health, ref bool removeDebuffs, ref string chatText) {
			if (!EdgeSystem.Active || !Main.CurrentFrameFlags.AnyActiveBossNPC) return true;
			chatText = Language.GetTextValue("Mods.NotOriginal.Edge.NurseBoss");
			return false;
		}

		public override void PostNurseHeal(NPC nurse, int health, bool removeDebuffs, int price) => resync = true;

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			// Only a real hit this tick counts, not a drain, and only from above the Edge.
			if (!EdgeSystem.Active || guard > 0 || hurtTick != Main.GameUpdateCount || lifeBeforeHurt < EdgeLife) return true;
			guard = GuardCooldown;
			Player.statLife = 1;
			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = -0.4f }, Player.Center);
			CombatText.NewText(Player.Hitbox, new Color(255, 90, 80), Language.GetTextValue("Mods.NotOriginal.Edge.Guard"), true);
			for (int i = 0; i < 24; i++) Dust.NewDustPerfect(Player.Center, DustID.LifeDrain, Main.rand.NextVector2CircularEdge(6f, 6f), 60, default, 1.5f).noGravity = true;
			return false;
		}

		// ------------------------------------------------------------------ debuffs

		bool Has(int buff) => Player.HasBuff(buff);
		bool Burning => Has(BuffID.OnFire) || Has(BuffID.OnFire3) || Has(BuffID.CursedInferno) || Has(BuffID.ShadowFlame);
		bool Moving => Player.velocity.LengthSquared() > 4f;

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (!EdgeSystem.Active) return;
			lifeBeforeHurt = Player.statLife;
			hurtTick = Main.GameUpdateCount;
			if (!Above) modifiers.FinalDamage *= 1.15f;
			int piled = 0;
			foreach (int b in Harmful) if (Has(b)) piled++;
			if (piled > 0) modifiers.FinalDamage *= 1f + 0.04f * Math.Min(5, piled);
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo) {
			if (!EdgeSystem.Active) return;
			if (npc.boss) Player.AddBuff(ModContent.BuffType<Shaken>(), 240);
			else if (Main.rand.NextBool(4)) Player.AddBuff(ModContent.BuffType<OpenWound>(), 600);
		}

		/// <summary>Poison and venom spoil healing potions.</summary>
		public override void GetHealLife(Item item, bool quickHeal, ref int healValue) {
			if (EdgeSystem.Active && (Has(BuffID.Poisoned) || Has(BuffID.Venom) || Player.HasBuff<Choking>())) healValue = healValue * 6 / 10;
		}

		public override void PreUpdateBuffs() {
			if (frozenRest > 0) frozenRest--;
			stillFor = Moving ? 0 : stillFor + 1;
			if (!EdgeSystem.Active) return;
			// Chilled for 4 seconds in a row freezes you for a moment.
			chilledFor = Has(BuffID.Chilled) ? chilledFor + 1 : 0;
			if (chilledFor >= 240 && frozenRest <= 0 && !Player.buffImmune[BuffID.Frozen]) {
				chilledFor = 0;
				frozenRest = 900;
				Player.AddBuff(BuffID.Frozen, 50);
			}
			// Standing still closes wounds and smothers flames.
			if (stillFor >= 90) {
				Player.ClearBuff(ModContent.BuffType<OpenWound>());
				Player.ClearBuff(BuffID.Bleeding);
			}
			if (stillFor > 20) {
				foreach (int b in new[] { BuffID.OnFire, BuffID.OnFire3, BuffID.CursedInferno, BuffID.ShadowFlame }) {
					int i = Player.FindBuffIndex(b);
					if (i >= 0 && Player.buffTime[i] > 3) Player.buffTime[i] -= 2;
				}
			}
		}

		public override void UpdateBadLifeRegen() {
			if (!EdgeSystem.Active || !Moving) return;
			// lifeRegen counts half points of life per second.
			if (Burning) Drain(0.02f); // running fans the flames
			if (Player.HasBuff<OpenWound>() || Has(BuffID.Bleeding)) {
				Drain(0.015f);
				if (Main.rand.NextBool(4)) Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood);
			}
		}

		/// <summary>Takes a share of max life per second. Only call from UpdateBadLifeRegen.</summary>
		public void Drain(float share) {
			if (Player.lifeRegen > 0) Player.lifeRegen = 0;
			Player.lifeRegenTime = 0;
			Player.lifeRegen -= Math.Max(2, (int)(Player.statLifeMax2 * share * 2f));
		}
	}

	/// <summary>Healing potions can't be used above the Edge, so none are wasted.</summary>
	public class EdgePotions : GlobalItem
	{
		public override void Load() {
			On_Player.QuickHeal += (orig, self) => {
				if (!self.dead && self.TryGetModPlayer(out EdgePlayer e) && e.PotionBlocked()) return;
				orig(self);
			};
		}

		public override bool CanUseItem(Item item, Player player) => !(item.healLife > 0 && item.potion && player.GetModPlayer<EdgePlayer>().PotionBlocked());
	}
}
