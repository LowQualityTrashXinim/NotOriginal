using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// The biome gate hazard. Inside a closed biome the player has a short grace period, then loses a share of max life
	/// every second that grows the longer they stay. Leaving lets the exposure fade twice as fast as it built up.
	/// </summary>
	public class BiomeGatePlayer : ModPlayer
	{
		/// <summary>Ticks before a closed biome hurts: 3 seconds, or 1 in Living On Edge.</summary>
		public static int Grace => Edge.EdgeSystem.Active ? 60 : 180;
		const float StartDrain = 0.03f;
		const float DrainPerSecond = 0.015f;
		const float MaxDrain = 0.25f;

		/// <summary>The closed gate the player is in this tick, or null.</summary>
		public Gate? gate;
		/// <summary>Ticks of build-up; the drain starts past <see cref="Grace"/>.</summary>
		public int exposure;
		Gate? warned;

		/// <summary>Share of max life lost per second right now.</summary>
		public float DrainFraction => exposure <= Grace ? 0f : Math.Min(MaxDrain, StartDrain + DrainPerSecond * (exposure - Grace) / 60f);

		public override void PreUpdateBuffs() {
			gate = BiomeGateSystem.ClosedGateAt(Player);
			if (gate is Gate g) {
				exposure++;
				Player.AddBuff(ModContent.BuffType<Unwelcome>(), 2);
				if (warned != g && Player.whoAmI == Main.myPlayer) {
					warned = g;
					Main.NewText(Language.GetTextValue("Mods.NotOriginal.Progression.Rejected",
						Language.GetTextValue("Mods.NotOriginal.Progression.Gates." + g),
						ProgressionKeys.BossName(BiomeGateSystem.KeyOf(g)),
						ProgressionKeys.SummonHint(BiomeGateSystem.KeyOf(g))), new Color(200, 90, 255));
				}
			}
			else {
				exposure = Math.Max(0, exposure - 2);
				if (exposure == 0) {
					warned = null;
				}
			}
		}

		public override void UpdateBadLifeRegen() {
			if (gate == null || exposure <= Grace) {
				return;
			}
			if (Player.lifeRegen > 0) {
				Player.lifeRegen = 0;
			}
			Player.lifeRegenTime = 0;
			// lifeRegen counts half points of life per second.
			Player.lifeRegen -= (int)(Player.statLifeMax2 * DrainFraction * 2f);
			if (Main.rand.NextBool(3)) {
				Dust d = Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Shadowflame, 0f, -1.5f, 120);
				d.noGravity = true;
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (gate is Gate g && exposure > Grace && !damageSource.TryGetCausingEntity(out _)) {
				damageSource = PlayerDeathReason.ByCustomReason(Language.GetTextValue("Mods.NotOriginal.Progression.Death",
					Player.name, Language.GetTextValue("Mods.NotOriginal.Progression.Gates." + g)));
			}
			return true;
		}
	}
}
