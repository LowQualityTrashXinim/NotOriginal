using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs.Edge;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Edge
{
	public enum Hazard { Cold, Heat, Dark, Spores, Blight, Count }

	/// <summary>
	/// The world of Living On Edge. Each place slowly fills a meter while you're unprotected; once full, its debuff stays until
	/// the meter is back under 60%. Every hazard has a remedy, and none build up in town or during a boss fight.
	/// Lightning, cave-ins and falling stars are separate: they strike now and then, always with a warning.
	/// </summary>
	public class EdgeHazardPlayer : ModPlayer
	{
		public readonly float[] meter = new float[(int)Hazard.Count];
		readonly bool[] full = new bool[(int)Hazard.Count];
		readonly bool[] told = new bool[(int)Hazard.Count];
		int strike = 1200, bite, breath;

		/// <summary>Seconds of exposure that fill each meter.</summary>
		static int FillTime(Hazard h) => h switch { Hazard.Cold => 50, Hazard.Heat => 60, Hazard.Dark => 12, _ => 90 };

		static int Debuff(Hazard h) => h switch {
			Hazard.Cold => ModContent.BuffType<Frostbitten>(),
			Hazard.Heat => ModContent.BuffType<Heatstroke>(),
			Hazard.Dark => ModContent.BuffType<HuntedByTheDark>(),
			Hazard.Spores => ModContent.BuffType<Choking>(),
			_ => ModContent.BuffType<Blighted>(),
		};

		/// <summary>Projectile damage for the current stage of the world.</summary>
		static int Damage => NPC.downedMoonlord ? 130 : NPC.downedPlantBoss ? 95 : Main.hardMode ? 70 : NPC.downedBoss2 ? 40 : 26;

		bool Underground => Player.ZoneDirtLayerHeight || Player.ZoneRockLayerHeight;
		bool Safe => Player.townNPCs >= 2f;

		/// <summary>Nothing solid and no wall for 40 tiles above the player.</summary>
		bool OpenSky() {
			Point t = Player.Top.ToTileCoordinates();
			for (int y = t.Y; y > t.Y - 40 && y > 5; y--) {
				Tile tile = Framing.GetTileSafely(t.X, y);
				if (tile.WallType != WallID.None && y == t.Y) return false;
				if (tile.HasUnactuatedTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType]) return false;
			}
			return true;
		}

		bool Exposed(Hazard h) => h switch {
			Hazard.Cold => Player.ZoneSnow && (Underground || !Main.dayTime || Main.raining)
				&& !Player.HasBuff(BuffID.Campfire) && !Player.HasBuff(BuffID.Warmth) && !Player.HasBuff(BuffID.OnFire),
			Hazard.Heat => !Player.wet && !Player.HasBuff(BuffID.Wet)
				&& (Player.ZoneUnderworldHeight && !Player.HasBuff(BuffID.ObsidianSkin) || Player.ZoneDesert && Main.dayTime && !Main.raining && !Underground && OpenSky()),
			Hazard.Dark => Underground && Lighting.Brightness((int)(Player.Center.X / 16f), (int)(Player.Center.Y / 16f)) < 0.12f,
			Hazard.Spores => (Player.ZoneJungle && Underground || Player.ZoneGlowshroom)
				&& !Player.buffImmune[BuffID.Poisoned] && !Player.HasBuff(BuffID.Gills),
			_ => (Player.ZoneCorrupt || Player.ZoneCrimson) && !Player.HasBuff(BuffID.Sunflower) && !Player.buffImmune[BuffID.Weak],
		};

		public override void OnEnterWorld() => Reset();
		public override void OnRespawn() => Reset();

		void Reset() {
			Array.Clear(meter);
			Array.Clear(full);
			strike = 1200;
		}

		// After equipment, so immunities from accessories count. Only the player's own client knows the light level.
		public override void PostUpdateEquips() {
			if (!EdgeSystem.Hazards || Player.dead) {
				if (meter[0] + meter[1] + meter[2] + meter[3] + meter[4] > 0f) Reset();
				return;
			}
			if (Player.whoAmI == Main.myPlayer) UpdateMeters();
			if (full[(int)Hazard.Blight]) Player.statLifeMax2 = Player.statLifeMax2 * 3 / 4;
			if (Main.netMode != NetmodeID.MultiplayerClient) UpdateStrikes();
			UpdateWater();
		}

		void UpdateMeters() {
			bool boss = Main.CurrentFrameFlags.AnyActiveBossNPC;
			bool gated = BiomeGateSystem.ClosedGateAt(Player) != null; // the gate is punishment enough
			for (int i = 0; i < meter.Length; i++) {
				Hazard h = (Hazard)i;
				bool exposed = !Safe && !gated && Exposed(h);
				if (!exposed) meter[i] = Math.Max(0f, meter[i] - 1f / 480f);
				else if (!boss) meter[i] = Math.Min(1f, meter[i] + 1f / (FillTime(h) * 60f));
				if (meter[i] >= 1f) full[i] = true;
				else if (meter[i] < 0.6f) full[i] = false;
				if (full[i]) Player.AddBuff(Debuff(h), 2);
				if (meter[i] >= 0.35f && !told[i]) {
					told[i] = true;
					Main.NewText(Language.GetTextValue("Mods.NotOriginal.Edge.Warn." + h), new Color(255, 190, 120));
				}
			}
			// The dark doesn't drain you, it bites.
			if (full[(int)Hazard.Dark]) {
				if (++bite >= 120) {
					bite = 0;
					SoundEngine.PlaySound(SoundID.NPCHit54, Player.Center);
					Player.Hurt(PlayerDeathReason.ByCustomReason(Language.GetTextValue("Mods.NotOriginal.Edge.Death.Dark", Player.name)), Math.Max(10, Player.statLifeMax2 / 8), 0);
				}
			}
			else bite = 60;
		}

		public override void UpdateBadLifeRegen() {
			if (!EdgeSystem.Hazards) return;
			EdgePlayer e = Player.GetModPlayer<EdgePlayer>();
			if (full[(int)Hazard.Cold]) e.Drain(0.015f);
			if (full[(int)Hazard.Heat]) e.Drain(0.015f);
			if (full[(int)Hazard.Spores]) e.Drain(0.01f);
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource) {
			if (!EdgeSystem.Hazards || hitDirection != 0 || damageSource.SourceCustomReason != null || damageSource.TryGetCausingEntity(out _)) return true;
			foreach (Hazard h in new[] { Hazard.Cold, Hazard.Heat, Hazard.Spores }) {
				if (!full[(int)h] || Player.lifeRegen >= 0) continue;
				damageSource = PlayerDeathReason.ByCustomReason(Language.GetTextValue("Mods.NotOriginal.Edge.Death." + h, Player.name));
				break;
			}
			return true;
		}

		// ------------------------------------------------------------------ strikes

		/// <summary>Every 20 to 45 seconds, something happens if the place allows it.</summary>
		void UpdateStrikes() {
			if (Safe || Main.CurrentFrameFlags.AnyActiveBossNPC || --strike > 0) return;
			strike = Main.rand.Next(1200, 2700);
			if (Underground && !Player.ZoneDungeon) {
				CaveIn(Player.Center + new Vector2(Player.velocity.X * 20f, 0f), 4);
				return;
			}
			if (!Player.ZoneOverworldHeight || !OpenSky()) return;
			if (Main.raining && !Player.ZoneSnow) {
				// Two bolts: where you are, then where you're running.
				Bolt(Player.Center.X);
				Bolt(Player.Center.X + Math.Sign(Player.velocity.X == 0f ? Player.direction : Player.velocity.X) * 220f);
				strike /= 2; // storms strike twice as often
			}
			else if (!Main.dayTime) {
				for (int i = 0; i < 3; i++) Drop(new Vector2(Player.Center.X + Main.rand.NextFloat(-220f, 220f), Player.Center.Y - 560f), 60 + i * 15, HColor.Star);
			}
		}

		void Bolt(float x) => Projectile.NewProjectile(Player.GetSource_Misc("Edge"), new Vector2(x, Player.Center.Y - 1000f), new Vector2(0f, 1300f),
			ModContent.ProjectileType<HBeam>(), Damage / 2, 0f, Main.myPlayer, MathHelper.PiOver2, HColor.Star);

		void Drop(Vector2 at, int warning, int color) => Projectile.NewProjectile(Player.GetSource_Misc("Edge"), at, Vector2.Zero,
			ModContent.ProjectileType<HFalling>(), Damage / 2, 0f, Main.myPlayer, color, warning);

		/// <summary>Rocks shake loose from the ceiling over a spot. Nothing happens where the roof is out of sight.</summary>
		public void CaveIn(Vector2 around, int count) {
			bool any = false;
			for (int i = 0; i < count; i++) {
				Point t = (around + new Vector2((i - (count - 1) / 2f) * 70f + Main.rand.NextFloat(-20f, 20f), 0f)).ToTileCoordinates();
				for (int up = 3; up < 32; up++) {
					Tile tile = Framing.GetTileSafely(t.X, t.Y - up);
					if (!tile.HasUnactuatedTile || !Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]) continue;
					Drop(new Vector2(t.X * 16f + 8f, (t.Y - up + 1) * 16f + 8f), 50 + i * 6, HColor.Earth);
					any = true;
					break;
				}
			}
			if (any) SoundEngine.PlaySound(SoundID.WormDig with { Pitch = -0.5f }, around);
		}

		// ------------------------------------------------------------------ water

		/// <summary>The ocean pulls you out to sea and air runs out faster everywhere.</summary>
		void UpdateWater() {
			if (!Player.wet || Player.lavaWet || Player.honeyWet) return;
			if (Player.ZoneBeach && Player.grappling[0] < 0 && !Player.mount.Active) Player.velocity.X += (Player.Center.X < Main.maxTilesX * 8f ? -1f : 1f) * 0.05f;
			if (!Player.gills && !Player.merman && Collision.DrownCollision(Player.position, Player.width, Player.height, Player.gravDir) && ++breath % 14 == 0 && Player.breath > 0) Player.breath--;
		}
	}

	/// <summary>Digging underground sometimes brings the ceiling down.</summary>
	public class EdgeDigging : GlobalTile
	{
		static uint last;

		public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem) {
			if (fail || effectOnly || WorldGen.gen || !EdgeSystem.Hazards || Main.netMode == NetmodeID.MultiplayerClient || j < Main.worldSurface || !Main.tileSolid[type]) return;
			if (Main.GameUpdateCount - last < 600 || Main.CurrentFrameFlags.AnyActiveBossNPC || !Main.rand.NextBool(70)) return;
			Player p = Main.player[Player.FindClosest(new Vector2(i * 16f, j * 16f), 16, 16)];
			if (!p.active || p.dead || p.Distance(new Vector2(i * 16f, j * 16f)) > 400f) return;
			last = Main.GameUpdateCount;
			p.GetModPlayer<EdgeHazardPlayer>().CaveIn(p.Center, 3);
		}
	}
}
