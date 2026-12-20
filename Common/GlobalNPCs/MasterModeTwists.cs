using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>
	/// Master Mode twists for the bosses whose own code has no Master Mode change (Burrowmother, Lanternkeeper,
	/// Tick & Tock and Heartbloom have theirs in their own files). Each adds one extra pattern on a timer:
	///   Rootwarden: every 5s, 3 roots burst ahead of the player
	///   Cinderbell: every 6s, 10 embers spill from the bell and fall
	///   GloomcapSovereign: every 5s, a spore cloud bursts on the player after 1s
	///   SerMirrin: (see OnHit: 1 in 6 hits are countered with 3 steel shards)
	///   VerdantColossus: every 4s, ground waves run both ways from its feet
	///   CantorOfTheDeep: every 6s, a sonic shockwave
	///   Rimeheart: every 5s, 4 icicles fall over the player
	///   MirageMatriarch: every 7s, a fan of 5 sand lances from off-screen
	///   Refractor: every 6s, a slowly turning prism beam aimed at the player
	///   Archivist: every 5s, two ink lines cross on the player
	///   DuneSovereign: every 6s, a circle of 6 curse glyphs closes around the player
	///   StarfallHerald: every 4s, 3 stars fall near the player
	///   Penumbra: every 6s, Darkness for 3s and a 16-bolt eclipse ring
	///   Cartographer: every 6s, a gridline across and down through the player
	///   TheUnwritten: every 5s, 5 spears of light fall over the player
	///   TheOriginal: every 4s, alternately a 16-bolt ring or 4 falling spikes
	///   Mimesis: every 5s, its reflection on the far side of the player fires 5 shards
	/// </summary>
	public class MasterModeTwists : GlobalNPC
	{
		public override bool InstancePerEntity => true;
		int timer, casts;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => lateInstantiation && (entity.boss || entity.ModNPC is global::NotOriginal.Content.NPCs.SerMirrin.SerMirrin);

		public override void PostAI(NPC npc) {
			if (!Main.masterMode || Main.netMode == NetmodeID.MultiplayerClient || npc.ModNPC == null || npc.ModNPC.Mod != Mod) {
				return;
			}
			if (npc.target < 0 || npc.target >= Main.maxPlayers) {
				return;
			}
			Player p = Main.player[npc.target];
			if (!p.active || p.dead || npc.Distance(p.Center) > 3000f) {
				return;
			}
			NPC n = npc;
			MasterModeTwists t = this;
			if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Rootwarden.Rootwarden>()) {
				if (++t.timer % 300 == 0) {
					for (int i = -1; i <= 1; i++) Zone(n, p.Bottom + new Vector2(p.velocity.X * 30f + i * 90f, 0f), 50f, 50, 18, HColor.Leaf);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Cinderbell.Cinderbell>()) {
				if (++t.timer % 360 == 0) {
					Ring(n, n.Center, 10, 4f, 26, HColor.Brass, Main.rand.NextFloat(6.28f), 3);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Gloomcap.GloomcapSovereign>()) {
				if (++t.timer % 300 == 0) {
					Zone(n, p.Center, 90f, 60, 18, HColor.Ice);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.VerdantColossus.VerdantColossus>()) {
				if (++t.timer % 240 == 0) {
					GroundWave(n, n.Bottom, 7f, 24, HColor.Leaf); GroundWave(n, n.Bottom, -7f, 24, HColor.Leaf);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Cantor.CantorOfTheDeep>()) {
				if (++t.timer % 360 == 0) {
					ShockRing(n, n.Center, 7f, 900f, 44, HColor.Wisp);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Rimeheart.Rimeheart>()) {
				if (++t.timer % 300 == 0) {
					for (int i = 0; i < 4; i++) Falling(n, new Vector2(p.Center.X + (i - 1.5f) * 130f, p.Center.Y - 450f), 45, 60, HColor.Ice);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Matriarch.MirageMatriarch>()) {
				if (++t.timer % 420 == 0) {
					float side = Main.rand.NextBool() ? -700f : 700f; Fan(n, p.Center + new Vector2(side, 0f), p.Center, 5, 0.5f, 9f, 22, HColor.Sand);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Refractor.Refractor>()) {
				if (++t.timer % 360 == 0) {
					Beam(n, n.Center, (p.Center - n.Center).ToRotation(), 52, HColor.Holy, 0.008f, true);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Archivist.Archivist>()) {
				if (++t.timer % 300 == 0) {
					Beam(n, p.Center - new Vector2(900f, 0f), 0f, 85, HColor.Ink, 0f, false, 1800f); Beam(n, p.Center - new Vector2(0f, 900f), 1.5708f, 85, HColor.Ink, 0f, false, 1800f);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.DuneSovereign.DuneSovereign>()) {
				if (++t.timer % 360 == 0) {
					for (int i = 0; i < 6; i++) Zone(n, p.Center + (6.2832f * i / 6f).ToRotationVector2() * 220f, 70f, 60, 80, HColor.Sand);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Herald.StarfallHerald>()) {
				if (++t.timer % 240 == 0) {
					for (int i = 0; i < 3; i++) Falling(n, new Vector2(p.Center.X + Main.rand.NextFloat(-300f, 300f), p.Center.Y - 500f), 40, 85, HColor.Star);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Penumbra.Penumbra>()) {
				if (++t.timer % 360 == 0) {
					p.AddBuff(BuffID.Darkness, 180); Ring(n, n.Center, 16, 6f, 100, HColor.Eclipse, Main.rand.NextFloat(6.28f));
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Cartographer.Cartographer>()) {
				if (++t.timer % 360 == 0) {
					Beam(n, new Vector2(p.Center.X - 1000f, p.Center.Y), 0f, 120, HColor.Star, 0f, false, 2000f); Beam(n, new Vector2(p.Center.X, p.Center.Y - 1000f), 1.5708f, 120, HColor.Star, 0f, false, 2000f);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Unwritten.TheUnwritten>()) {
				if (++t.timer % 300 == 0) {
					for (int i = 0; i < 5; i++) Falling(n, new Vector2(p.Center.X + (i - 2) * 140f, p.Center.Y - 520f), 50, 190, HColor.Holy);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Original.TheOriginal>()) {
				if (++t.timer % 240 == 0) {
					if (t.casts++ % 2 == 0) Ring(n, n.Center, 16, 6.5f, 170, HColor.Holy, Main.rand.NextFloat(6.28f)); else for (int i = 0; i < 4; i++) Falling(n, new Vector2(p.Center.X + (i - 1.5f) * 160f, p.Center.Y - 500f), 45, 190, HColor.Sand);
				}
			}
			else if (npc.type == ModContent.NPCType<global::NotOriginal.Content.NPCs.Mimesis.Mimesis>()) {
				if (++t.timer % 300 == 0) {
					Fan(n, 2f * p.Center - n.Center, p.Center, 5, 0.6f, 9f, 110, HColor.Steel);
				}
			}
		}

		// Ser Mirrin: 1 in 6 of your hits are countered with a fan of 3 steel shards.
		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Counter(npc, player);

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (projectile.owner >= 0 && projectile.owner < Main.maxPlayers) {
				Counter(npc, Main.player[projectile.owner]);
			}
		}

		void Counter(NPC npc, Player player) {
			if (!Main.masterMode || Main.netMode == NetmodeID.MultiplayerClient || npc.ModNPC is not global::NotOriginal.Content.NPCs.SerMirrin.SerMirrin || casts > 0 || !Main.rand.NextBool(6)) {
				return;
			}
			casts = 30; // no more than one counter every 0.5s
			Fan(npc, npc.Center, player.Center, 3, 0.35f, 11f, 44, HColor.Steel);
		}

		public override void ResetEffects(NPC npc) {
			if (npc.ModNPC is global::NotOriginal.Content.NPCs.SerMirrin.SerMirrin && casts > 0) {
				casts--;
			}
		}

		// Same helpers as W6BossBase, for use from outside the boss (damage is halved like BossBase.Shoot).
		static void Shoot(NPC n, Vector2 at, Vector2 v, int type, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) =>
			Projectile.NewProjectile(n.GetSource_FromAI(), at, v, type, damage / 2, 0f, Main.myPlayer, ai0, ai1, ai2);

		static void Ring(NPC n, Vector2 from, int count, float speed, int damage, int color, float offset = 0f, int behaviour = 0) {
			for (int i = 0; i < count; i++) {
				Shoot(n, from, (offset + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, ModContent.ProjectileType<HOrb>(), damage, color, behaviour);
			}
		}

		static void Fan(NPC n, Vector2 from, Vector2 at, int count, float spread, float speed, int damage, int color) {
			float baseAngle = (at - from).ToRotation();
			for (int i = 0; i < count; i++) {
				float a = count == 1 ? baseAngle : baseAngle - spread / 2f + spread * i / (count - 1);
				Shoot(n, from, a.ToRotationVector2() * speed, ModContent.ProjectileType<HShard>(), damage, color);
			}
		}

		static void Beam(NPC n, Vector2 from, float angle, int damage, int color, float turnSpeed = 0f, bool follow = false, float length = 0f) =>
			Shoot(n, from, new Vector2(turnSpeed, length), ModContent.ProjectileType<HBeam>(), damage, angle, color, follow ? n.whoAmI + 1 : 0);

		static void Zone(NPC n, Vector2 at, float radius, int delay, int damage, int color) =>
			Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HZone>(), damage, color, radius, delay);

		static void Falling(NPC n, Vector2 at, int warning, int damage, int color) =>
			Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HFalling>(), damage, color, warning);

		static void ShockRing(NPC n, Vector2 at, float growth, float maxRadius, int damage, int color) =>
			Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HRing>(), damage, color, growth, maxRadius);

		static void GroundWave(NPC n, Vector2 at, float speed, int damage, int color) =>
			Shoot(n, at, new Vector2(speed, 0), ModContent.ProjectileType<HWave>(), damage, color);
	}
}
