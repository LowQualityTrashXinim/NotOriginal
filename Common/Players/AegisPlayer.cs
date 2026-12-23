using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Utils;

namespace NotOriginal.Common.Players
{
	/// <summary>
	/// Barrier and overheal.
	/// <para>Barrier: a second bar that soaks damage before life. It refills (over 3 seconds) once you haven't been hit
	/// for <see cref="barrierDelay"/> ticks. <see cref="barrierBlock"/> is how much damage one point stops.</para>
	/// <para>Overheal: healing past full life goes into the stat system's temporary life
	/// (<see cref="PlayerStatsHandle.TemporaryLife"/>), up to <see cref="overhealCap"/>; it drains 1 point every
	/// <see cref="overhealDecay"/> ticks.</para>
	/// Items set the "per tick" fields in UpdateAccessory; they reset every tick.
	/// </summary>
	public class AegisPlayer : ModPlayer
	{
		// per tick
		public float barrierMax;
		public float barrierBlock;
		public int barrierDelay;
		public bool breakShock;
		public int overhealCap;
		public int overhealDecay;

		// state
		public float barrier;
		int sinceHit;
		int lifeTrack;
		int pendingLife;

		public override void ResetEffects() {
			barrierMax = 0f;
			barrierBlock = 1f;
			barrierDelay = 300;
			breakShock = false;
			overhealCap = 0;
			overhealDecay = 30;
		}

		public override void PreUpdate() {
			lifeTrack = Player.statLife;
		}

		public override void PostUpdateEquips() {
			PlayerStatsHandle s = Player.ModPlayerStats();
			if (overhealCap > 0) {
				s.Set_TemporaryLife(overhealCap, overhealDecay);
				if (pendingLife > 0) {
					Player.statLife = Math.Min(Player.statLife + pendingLife, Player.statLifeMax2);
					pendingLife = 0;
				}
			}
			else {
				pendingLife = 0;
			}

			if (barrierMax <= 0f) {
				barrier = 0f;
				return;
			}
			sinceHit++;
			if (sinceHit >= barrierDelay && barrier < barrierMax) {
				barrier = Math.Min(barrierMax, barrier + barrierMax / 180f);
			}
			barrier = Math.Min(barrier, barrierMax);
		}

		/// <summary>Called for every heal on this player (see <see cref="AegisSystem"/>).</summary>
		public void Healed(int amount) {
			if (overhealCap <= 0 || amount <= 0) return;
			int before = lifeTrack;
			lifeTrack = Math.Min(before + amount, Player.statLifeMax2);
			int over = before + amount - Player.statLifeMax2;
			if (over <= 0) return;
			PlayerStatsHandle s = Player.ModPlayerStats();
			int room = overhealCap - s.TemporaryLife;
			int add = Math.Min(over, room);
			if (add <= 0) return;
			s.TemporaryLife += add;
			pendingLife += add;
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers) {
			if (barrier < 1f) return;
			modifiers.ModifyHurtInfo += Absorb;
		}

		void Absorb(ref Player.HurtInfo info) {
			int can = (int)(barrier * barrierBlock);
			int absorbed = Math.Min(info.Damage - 1, can);
			if (absorbed <= 0) return;
			info.Damage -= absorbed;
			barrier = Math.Max(0f, barrier - absorbed / barrierBlock);
			CombatText.NewText(Player.Hitbox, new Color(120, 220, 255), absorbed, false, true);
			if (barrier < 1f) Break();
		}

		void Break() {
			barrier = 0f;
			SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.6f }, Player.Center);
			for (int i = 0; i < 20; i++) {
				Dust d = Dust.NewDustPerfect(Player.Center, DustID.IceTorch, Main.rand.NextVector2CircularEdge(5f, 5f), 100, default, 1.4f);
				d.noGravity = true;
			}
			if (breakShock && Player.whoAmI == Main.myPlayer) {
				// Damage scales with the barrier size, not with weapons.
				Utilities.W5.Burst(Player.GetSource_Misc("Aegis"), Player.Center, 240f, (int)(barrierMax * 1.5f), 8f, Player.whoAmI, Utilities.W5Style.Light, DamageClass.Generic);
			}
		}

		public override void PostHurt(Player.HurtInfo info) {
			sinceHit = 0;
			lifeTrack = Player.statLife;
		}

		public override void OnRespawn() {
			barrier = 0f;
			pendingLife = 0;
		}
	}

	/// <summary>Reports every heal to <see cref="AegisPlayer.Healed"/>; HealEffect is called by potions, Player.Heal and life steal alike.</summary>
	public class AegisSystem : ModSystem
	{
		public override void Load() {
			On_Player.HealEffect += OnHealEffect;
		}

		static void OnHealEffect(On_Player.orig_HealEffect orig, Player self, int healAmount, bool broadcast) {
			if (self.whoAmI == Main.myPlayer && self.TryGetModPlayer(out AegisPlayer a)) {
				a.Healed(healAmount);
			}
			orig(self, healAmount, broadcast);
		}
	}

	/// <summary>A thin barrier bar under the player.</summary>
	public class BarrierBarLayer : PlayerDrawLayer
	{
		public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.FrontAccFront);

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) {
			Player p = drawInfo.drawPlayer;
			return drawInfo.shadow == 0f && !p.dead && p.TryGetModPlayer(out AegisPlayer a) && a.barrierMax > 0f;
		}

		protected override void Draw(ref PlayerDrawSet drawInfo) {
			Player p = drawInfo.drawPlayer;
			AegisPlayer a = p.GetModPlayer<AegisPlayer>();
			const int w = 34;
			Vector2 at = new Vector2((int)(p.Center.X - Main.screenPosition.X - w / 2), (int)(p.Bottom.Y - Main.screenPosition.Y + 6 + p.gfxOffY));
			int fill = (int)(w * MathHelper.Clamp(a.barrier / a.barrierMax, 0f, 1f));
			drawInfo.DrawDataCache.Add(new DrawData(TextureAssets.MagicPixel.Value, at, new Rectangle(0, 0, w + 2, 4), new Color(10, 20, 40, 200)));
			if (fill > 0) {
				drawInfo.DrawDataCache.Add(new DrawData(TextureAssets.MagicPixel.Value, at + new Vector2(1, 1), new Rectangle(0, 0, fill, 2), new Color(120, 220, 255, 230)));
			}
		}
	}
}
