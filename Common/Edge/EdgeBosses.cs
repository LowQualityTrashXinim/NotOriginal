using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.NPCs.Enemies;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Edge
{
	/// <summary>
	/// Living On Edge gives every boss, vanilla ones too, one extra attack on a timer (5 to 6.5 seconds). Below 35% life the
	/// timer runs 30% faster. All of them are warned: markers and lines before they hurt, or shots that start well away from you.
	///   King Slime: waves run along the ground both ways and gel rains between them
	///   Eye of Cthulhu: a fan of 5 shards from behind you
	///   Eater of Worlds: three pits open along your path
	///   Brain of Cthulhu: a ring closes in on you from outside
	///   Queen Bee: four stingers drop in a row over you
	///   Skeletron: skull orbs hang in the air, then rush you
	///   Deerclops: the ground erupts ahead and behind you
	///   Wall of Flesh: a beam sweeps up through your path
	///   Queen Slime: crystals burst out and fall back down
	///   Retinazer: a beam cuts off your escape
	///   Spazmatism: cursed fire bursts along your path
	///   The Destroyer: two beams fall either side of you
	///   Skeletron Prime: bombs hang in the air, then rush you
	///   Plantera: thorns burst in a ring around you
	///   Golem: the temple shakes: a shock ring and falling stones
	///   Duke Fishron: two waterspouts trap you
	///   Empress of Light: three lines of light cross on you
	///   Lunatic Cultist: lightning strikes you and the spot you run to
	///   Moon Lord: a ring closes in while a beam crosses you
	///   Rootwarden: the ground remembers: roots erupt three times on the same spots
	///   Burrowmother: the burrow caves in ahead of you while waves run through the dirt
	///   Gloomcap Sovereign: a ring of spore caps closes you in
	///   Mirage Matriarch: two mirage lines cross on you
	///   The Lanternkeeper: wisps hang in the air, then rush you
	///   Cinderbell: the toll answers from your other side
	///   Verdant Colossus: every step brings branches down
	///   Cantor of the Deep: an echo of the song rises behind you
	///   Ser Mirrin: blades from both sides at once
	///   Refractor: three beams split from its heart around you
	///   Tick: a row of gears drops from one side to the other
	///   Tock: gears hang in the air, then rush you
	///   Rimeheart: ice bursts along your path
	///   The Archivist: three ruled lines cross the page
	///   Heartbloom: petals burst in a ring around you
	///   The Dune Sovereign: a wall of sand blades drops from one side to the other
	///   Starfall Herald: stars fall on your path
	///   Penumbra: moths close in on you from the dark
	///   The Cartographer: a square of survey lines is ruled around you
	///   Mimesis: you are attacked from both sides by the same fan
	///   The Original: a closing ring, then the ground under you
	///   The Unwritten: your place on the page is crossed out
	/// </summary>
	public class EdgeBosses : GlobalNPC
	{
		delegate void Attack(NPC n, Player p, int damage);

		static Dictionary<int, (int period, int damage, Attack attack)> attacks;

		float timer;

		public override bool InstancePerEntity => true;

		static void Add(int type, int period, int damage, Attack attack) => attacks[type] = (period, damage, attack);

		/// <summary>Damage is what a hit does in Normal mode before defense.</summary>
		static void Fill() {
			attacks = new();
			Add(NPCID.KingSlime, 300, 30, (n, p, d) => { Wave(n, n.Bottom, 6f, d); Wave(n, n.Bottom, -6f, d); Rain(n, p, 3, 180f, d, HColor.Star); });
			Add(NPCID.EyeofCthulhu, 330, 28, (n, p, d) => { Fan(n, Behind(n, p), p.Center, 5, 0.7f, 8f, d, HColor.Blood); });
			Add(NPCID.EaterofWorldsHead, 330, 28, (n, p, d) => { Trail(n, p, 3, 70f, d, HColor.Leaf); });
			Add(NPCID.BrainofCthulhu, 330, 30, (n, p, d) => { Closing(n, p, 8, 420f, 5f, d, HColor.Blood); });
			Add(NPCID.QueenBee, 300, 30, (n, p, d) => { Rain(n, p, 4, 130f, d, HColor.Brass); });
			Add(NPCID.SkeletronHead, 330, 36, (n, p, d) => { Ring(n, n.Center, 7, 7f, d, HColor.Steel, 4); });
			Add(NPCID.Deerclops, 330, 36, (n, p, d) => { Trail(n, p, 4, 75f, d, HColor.Ice); });
			Add(NPCID.WallofFlesh, 270, 50, (n, p, d) => { Beam(n, n.Center, (p.Center - n.Center).ToRotation() + 0.35f, d, HColor.Blood, -0.01f, true); });
			Add(NPCID.QueenSlimeBoss, 300, 60, (n, p, d) => { Ring(n, n.Center, 12, 8f, d, HColor.Petal, 3); });
			Add(NPCID.Retinazer, 330, 60, (n, p, d) => { Beam(n, n.Center, (p.Center + p.velocity * 40f - n.Center).ToRotation(), d, HColor.Blood, 0f, true); });
			Add(NPCID.Spazmatism, 330, 60, (n, p, d) => { Trail(n, p, 4, 80f, d, HColor.Leaf); });
			Add(NPCID.TheDestroyer, 300, 64, (n, p, d) => { Column(n, p.Center.X - 170f, p, d, HColor.Blood); Column(n, p.Center.X + 170f, p, d, HColor.Blood); });
			Add(NPCID.SkeletronPrime, 330, 64, (n, p, d) => { Ring(n, n.Center, 9, 8f, d, HColor.Brass, 4); });
			Add(NPCID.Plantera, 300, 70, (n, p, d) => { Cage(n, p, 7, 210f, 65f, d, HColor.Leaf); });
			Add(NPCID.Golem, 300, 76, (n, p, d) => { Shock(n, n.Center, d, HColor.Sand); Rain(n, p, 4, 150f, d, HColor.Earth); });
			Add(NPCID.DukeFishron, 330, 84, (n, p, d) => { Column(n, p.Center.X - 200f, p, d, HColor.Wisp); Column(n, p.Center.X + 200f, p, d, HColor.Wisp); Ring(n, n.Center, 8, 7f, d, HColor.Wisp, 1); });
			Add(NPCID.HallowBoss, 330, 88, (n, p, d) => { for (int i = 0; i < 3; i++) Line(n, p.Center, MathHelper.Pi * i / 3f + n.whoAmI, d, HColor.Petal); });
			Add(NPCID.CultistBoss, 300, 90, (n, p, d) => { Column(n, p.Center.X, p, d, HColor.Star); Column(n, p.Center.X + p.velocity.X * 45f, p, d, HColor.Star); });
			Add(NPCID.MoonLordCore, 330, 110, (n, p, d) => { Closing(n, p, 10, 520f, 6f, d, HColor.Wisp); Line(n, p.Center, Main.rand.NextFloat(MathHelper.Pi), d, HColor.Wisp); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Rootwarden.Rootwarden>(), 330, 18, (n, p, d) => { for (int k = 0; k < 3; k++) for (int i = -1; i <= 1; i++) Zone(n, p.Bottom + new Vector2(i * 130f, 0f), 45f, 55 + k * 70, d, HColor.Leaf); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Burrowmother.Burrowmother>(), 330, 22, (n, p, d) => { Rain(n, p, 3, 120f, d, HColor.Earth); Wave(n, n.Bottom, 6f, d); Wave(n, n.Bottom, -6f, d); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Gloomcap.GloomcapSovereign>(), 330, 24, (n, p, d) => { Cage(n, p, 6, 200f, 70f, d, HColor.Ice); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Matriarch.MirageMatriarch>(), 360, 28, (n, p, d) => { Line(n, p.Center, 0.6f, d, HColor.Sand); Line(n, p.Center, -0.6f, d, HColor.Sand); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Lanternkeeper.Lanternkeeper>(), 330, 28, (n, p, d) => { Ring(n, n.Center, 7, 7f, d, HColor.Wisp, 4); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Cinderbell.Cinderbell>(), 330, 34, (n, p, d) => { Shock(n, n.Center, d, HColor.Brass); Shock(n, Behind(n, p), d, HColor.Brass); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.VerdantColossus.VerdantColossus>(), 330, 34, (n, p, d) => { Wave(n, n.Bottom, 7f, d); Wave(n, n.Bottom, -7f, d); Rain(n, p, 4, 140f, d, HColor.Leaf); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Cantor.CantorOfTheDeep>(), 330, 54, (n, p, d) => { Shock(n, Behind(n, p), d, HColor.Wisp); Ring(n, Behind(n, p), 8, 6f, d, HColor.Wisp, 0); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.SerMirrin.SerMirrin>(), 330, 56, (n, p, d) => { Fan(n, p.Center - new Vector2(560f, 0f), p.Center, 3, 0.4f, 9f, d, HColor.Steel); Fan(n, p.Center + new Vector2(560f, 0f), p.Center, 3, 0.4f, 9f, d, HColor.Steel); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Refractor.Refractor>(), 330, 58, (n, p, d) => { for (int i = -1; i <= 1; i++) Beam(n, n.Center, (p.Center - n.Center).ToRotation() + i * 0.45f, d, HColor.Holy, 0f, false); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Clockwork.ClockworkTick>(), 330, 56, (n, p, d) => { Sweep(n, p, 7, 120f, d, HColor.Brass); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Clockwork.ClockworkTock>(), 390, 56, (n, p, d) => { Ring(n, n.Center, 9, 8f, d, HColor.Brass, 4); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Rimeheart.Rimeheart>(), 330, 66, (n, p, d) => { Trail(n, p, 5, 75f, d, HColor.Ice); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Archivist.Archivist>(), 330, 80, (n, p, d) => { for (int i = -1; i <= 1; i++) Line(n, p.Center + new Vector2(0f, i * 170f), 0f, d, HColor.Ink); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Heartbloom.Heartbloom>(), 330, 76, (n, p, d) => { Cage(n, p, 8, 220f, 65f, d, HColor.Petal); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.DuneSovereign.DuneSovereign>(), 330, 86, (n, p, d) => { Sweep(n, p, 8, 115f, d, HColor.Sand); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Herald.StarfallHerald>(), 330, 90, (n, p, d) => { Rain(n, p, 5, 130f, d, HColor.Star); Trail(n, p, 2, 90f, d, HColor.Star); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Penumbra.Penumbra>(), 330, 96, (n, p, d) => { Closing(n, p, 10, 500f, 5.5f, d, HColor.Eclipse); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Cartographer.Cartographer>(), 330, 104, (n, p, d) => { for (int i = -1; i <= 1; i += 2) { Line(n, p.Center + new Vector2(0f, i * 180f), 0f, d, HColor.Star); Line(n, p.Center + new Vector2(i * 180f, 0f), MathHelper.PiOver2, d, HColor.Star); } });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Mimesis.Mimesis>(), 330, 120, (n, p, d) => { Fan(n, n.Center, p.Center, 5, 0.7f, 9f, d, HColor.Steel); Fan(n, Behind(n, p), p.Center, 5, 0.7f, 9f, d, HColor.Steel); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Original.TheOriginal>(), 330, 160, (n, p, d) => { Closing(n, p, 12, 560f, 6.5f, d, HColor.Holy); Trail(n, p, 3, 85f, d, HColor.Holy); });
			Add(ModContent.NPCType<global::NotOriginal.Content.NPCs.Unwritten.TheUnwritten>(), 330, 190, (n, p, d) => { Line(n, p.Center, MathHelper.PiOver4, d, HColor.Ink); Line(n, p.Center, -MathHelper.PiOver4, d, HColor.Ink); Ring(n, n.Center, 14, 7f, d, HColor.Ink, 1); });
		}

		public override void Unload() => attacks = null;

		public override void PostAI(NPC npc) {
			if (!EdgeSystem.Active || Main.netMode == NetmodeID.MultiplayerClient) return;
			if (attacks == null) Fill();
			if (!attacks.TryGetValue(npc.type, out var a) || !npc.HasValidTarget) return;
			Player p = Main.player[npc.target];
			if (npc.Distance(p.Center) > 2400f) return;
			// A split Eater of Worlds has many heads: only the first one attacks.
			if (npc.type == NPCID.EaterofWorldsHead && NPC.FindFirstNPC(npc.type) != npc.whoAmI) return;
			timer += npc.life < npc.lifeMax * 0.35f ? 1.43f : 1f;
			if (timer < a.period) return;
			timer = 0f;
			a.attack(npc, p, a.damage);
		}

		// ------------------------------------------------------------------ building blocks

		// Hostile projectile damage is doubled by the game, so it is halved here.
		static void Shoot(NPC n, Vector2 at, Vector2 v, int type, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) =>
			Projectile.NewProjectile(n.GetSource_FromAI(), at, v, type, damage / 2, 0f, Main.myPlayer, ai0, ai1, ai2);

		/// <summary>The boss's mirrored position on your other side, at least 25 tiles away.</summary>
		static Vector2 Behind(NPC n, Player p) {
			Vector2 away = p.Center - n.Center;
			return p.Center + away.SafeNormalize(Vector2.UnitX) * Math.Clamp(away.Length(), 400f, 700f);
		}

		static void Zone(NPC n, Vector2 at, float radius, int delay, int damage, int color) =>
			Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HZone>(), damage, color, radius, delay);

		/// <summary>Marked bursts along the way you're moving, one after another.</summary>
		static void Trail(NPC n, Player p, int count, float radius, int damage, int color) {
			for (int i = 0; i < count; i++) Zone(n, p.Center + p.velocity * (i * 18f), radius, 50 + i * 14, damage, color);
		}

		/// <summary>Marked bursts in a ring around you. Standing in the middle is safe, and so is leaving early.</summary>
		static void Cage(NPC n, Player p, int count, float distance, float radius, int damage, int color) {
			for (int i = 0; i < count; i++) Zone(n, p.Center + (MathHelper.TwoPi * i / count).ToRotationVector2() * distance, radius, 60, damage, color);
		}

		static void Ring(NPC n, Vector2 from, int count, float speed, int damage, int color, int behaviour) {
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) Shoot(n, from, (off + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, ModContent.ProjectileType<HOrb>(), damage, color, behaviour);
		}

		/// <summary>A ring of orbs that starts far out and closes on where you were. One gap is always left open.</summary>
		static void Closing(NPC n, Player p, int count, float distance, float speed, int damage, int color) {
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 1; i < count; i++) {
				Vector2 dir = (off + MathHelper.TwoPi * i / count).ToRotationVector2();
				Shoot(n, p.Center + dir * distance, -dir * speed, ModContent.ProjectileType<HOrb>(), damage, color);
			}
		}

		static void Fan(NPC n, Vector2 from, Vector2 at, int count, float spread, float speed, int damage, int color) {
			float angle = (at - from).ToRotation();
			for (int i = 0; i < count; i++) Shoot(n, from, (angle - spread / 2f + spread * i / (count - 1)).ToRotationVector2() * speed, ModContent.ProjectileType<HShard>(), damage, color);
		}

		static void Beam(NPC n, Vector2 from, float angle, int damage, int color, float turn, bool follow) =>
			Shoot(n, from, new Vector2(turn, 0f), ModContent.ProjectileType<HBeam>(), damage, angle, color, follow ? n.whoAmI + 1 : 0);

		/// <summary>A beam across the whole screen through a point.</summary>
		static void Line(NPC n, Vector2 through, float angle, int damage, int color) =>
			Shoot(n, through - angle.ToRotationVector2() * 1000f, new Vector2(0f, 2000f), ModContent.ProjectileType<HBeam>(), damage, angle, color);

		static void Column(NPC n, float x, Player p, int damage, int color) => Line(n, new Vector2(x, p.Center.Y), MathHelper.PiOver2, damage, color);

		static void Falling(NPC n, Vector2 at, int warning, int damage, int color) =>
			Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HFalling>(), damage, color, warning);

		static void Rain(NPC n, Player p, int count, float gap, int damage, int color) {
			for (int i = 0; i < count; i++) Falling(n, new Vector2(p.Center.X + p.velocity.X * 20f + (i - (count - 1) / 2f) * gap, p.Center.Y - 480f), 45 + i * 6, damage, color);
		}

		/// <summary>Falls one after another from one side to the other.</summary>
		static void Sweep(NPC n, Player p, int count, float gap, int damage, int color) {
			int side = Main.rand.NextBool() ? 1 : -1;
			for (int i = 0; i < count; i++) Falling(n, new Vector2(p.Center.X + side * (i - (count - 1) / 2f) * gap, p.Center.Y - 480f), 40 + i * 10, damage, color);
		}

		/// <summary>An unbroken ring growing to 24 tiles, so it has to be outrun: it reaches full size in just under a second.</summary>
		static void Shock(NPC n, Vector2 at, int damage, int color) => Shoot(n, at, Vector2.Zero, ModContent.ProjectileType<HRing>(), damage, color, 7f, 380f);

		static void Wave(NPC n, Vector2 at, float speed, int damage) => Shoot(n, at, new Vector2(speed, 0f), ModContent.ProjectileType<HWave>(), damage, HColor.Earth);
	}
}
