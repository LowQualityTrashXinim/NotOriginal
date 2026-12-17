using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles.Hostile;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	// ============================== T0: from the start ==============================
	public class SaplingSprite : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(24, 24); Life(30, 2, 10); NPC.HitSound = SoundID.NPCHit7; }
		protected override int HitDust => DustID.Grass;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, 10, 110, 6f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<TwigsnapWand>(), 25);
	}

	/// <summary>Armoured shell: takes half damage from the front.</summary>
	public class MossbackBeetle : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 22); Life(55, 8, 14, 0.3f); NPC.HitSound = SoundID.NPCHit31; }
		protected override int HitDust => DustID.Grass;
		protected override bool FrontArmor => true;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && s.Player.ZoneOverworldHeight;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Heartwood>(), 3, 1, 2);
	}

	/// <summary>Hops out of the ground. Also the Burrowmother's brood.</summary>
	public class Burrowling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override void Stats() { Size(26, 20); Life(40, 4, 13); }
		protected override int HitDust => DustID.Dirt;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<BurrowlingPaw>(), 30);
	}

	/// <summary>Bursts into pebbles when it dies.</summary>
	public class CobbleCrawler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 30); Life(70, 12, 16, 0.2f); NPC.HitSound = SoundID.NPCHit2; }
		protected override int HitDust => DustID.Stone;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		public override void OnKill() => Burst(4, 5f, 12, HColor.Earth);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.StoneBlock, 1, 5, 12);
	}

	// ============================== T1: after the Eye of Cthulhu ==============================
	public class GlowcapShambler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 40); Life(90, 8, 20); }
		protected override int HitDust => DustID.GlowingMushroom;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundMushroom;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGlowshroom;
		protected override float Chance => 0.15f;
		public override void OnKill() => Burst(5, 3f, 16, HColor.Wisp);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<ShamblersClub>(), 25);
			Drop(npcLoot, ItemID.GlowingMushroom, 2, 2, 5);
		}
	}

	public class SporeBat : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(26, 20); Life(45, 4, 18); NPC.HitSound = SoundID.NPCHit7; }
		protected override int HitDust => DustID.GlowingMushroom;
		protected override int DashRate => 120;
		protected override float FlySpeed => 5f;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundMushroom;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGlowshroom;
		protected override float Chance => 0.15f;
	}

	public class LampWisp : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(22, 22); Life(50, 4, 16, 0.8f); NPC.HitSound = SoundID.NPCHit36; }
		protected override int HitDust => DustID.IceTorch;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Wisp, 14, 150, 4f, 1, 0f, 1);
		public override Color? GetAlpha(Color drawColor) => Color.White * 0.85f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<WispWax>(), 4);
	}

	/// <summary>Drips little fires as it walks.</summary>
	public class Candlewick : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(22, 42); Life(80, 6, 18); }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.Graveyard;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGraveyard || (!Main.dayTime && s.Player.ZoneOverworldHeight && Main.rand.NextBool(3));
		protected override void Extra(Player player) {
			if (Timer % 120 == 60 && Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom - new Vector2(0, 10), Vector2.Zero, ModContent.ProjectileType<HZone>(), 8, 0f, Main.myPlayer, HColor.Brass, 24f, 50f);
			}
			Lighting.AddLight(NPC.Top, 0.6f, 0.4f, 0.1f);
		}
	}

	// ============================== T2: after the evil boss ==============================
	/// <summary>Fast, and shimmers in and out of sight.</summary>
	public class MirageJackal : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 26); Life(110, 10, 24); NPC.HitSound = SoundID.NPCHit6; NPC.DeathSound = SoundID.NPCDeath4; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert && s.Player.ZoneOverworldHeight;
		protected override void Extra(Player player) {
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X * 1.04f, -4f, 4f);
			NPC.alpha = (int)(90 + 80 * System.Math.Sin(Timer * 0.05f));
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<JackalFangs>(), 25);
			Drop(npcLoot, ModContent.ItemType<MirageMirrorShard>(), 40);
		}
	}

	public class DuneSkipper : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override void Stats() { Size(30, 22); Life(90, 8, 22); }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert;
	}

	public class DustDevil : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 44); Life(100, 6, 22, 0.6f); NPC.HitSound = SoundID.NPCHit5; }
		protected override int HitDust => DustID.Sand;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert && s.Player.ZoneOverworldHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Sand, 18, 100, 7f, 1, 0f, 0, true);
	}

	public class ScarabSwarmer : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(20, 16); Life(60, 6, 20); NPC.HitSound = SoundID.NPCHit31; }
		protected override int HitDust => DustID.Sand;
		protected override int DashRate => 80;
		protected override float FlySpeed => 5f;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundDesert;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUndergroundDesert;
		protected override float Chance => 0.12f;
	}

	// ============================== T3: after Skeletron ==============================
	/// <summary>Tolls an expanding ring of sound.</summary>
	public class BellWraith : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 40); Life(160, 12, 30, 0.4f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Copper;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override void Extra(Player player) {
			if (Timer % 150 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 500f) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<HRing>(), 13, 0f, Main.myPlayer, HColor.Brass, 5f, 320f);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Wraithbell>(), 25);
	}

	/// <summary>Leaves burning patches behind it.</summary>
	public class CinderSlug : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 20); Life(180, 16, 32, 0.2f); NPC.lavaImmune = true; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight;
		protected override void Extra(Player player) {
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X, -1.2f, 1.2f);
			if (Timer % 90 == 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom - new Vector2(0, 8), Vector2.Zero, ModContent.ProjectileType<HZone>(), 14, 0f, Main.myPlayer, HColor.Blood, 26f, 45f);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Hellstone, 2, 2, 4);
	}

	public class ThornbackToad : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override void Stats() { Size(34, 26); Life(140, 10, 28); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, 24, 120, 8f, 1, 0f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Thornhide>(), 6);
	}

	public class VineLurker : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override void Stats() { Size(30, 40); Life(200, 14, 30, 0f); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && (s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight);
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, 26, 110, 7f, 3, 0.5f, 0, true);
	}

	// ============================== T4: Hardmode ==============================
	public class SirenEel : W6Enemy
	{
		protected override Archetype Kind => Archetype.Swimmer;
		protected override void Stats() { Size(40, 18); Life(380, 18, 55); }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach && s.Water;
		protected override float Chance => 0.2f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<SirenScale>(), 5);
	}

	public class PrismMoth : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(34, 26); Life(340, 20, 50); NPC.HitSound = SoundID.NPCHit32; }
		protected override int HitDust => DustID.PinkFairy;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, 40, 90, 6f, 3, 0.6f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<PrismShard>(), 6);
	}

	/// <summary>An echo of a knight. Lunges at you every few seconds.</summary>
	public class EchoKnight : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(520, 28, 60, 0.3f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override void Extra(Player player) {
			if (Timer % 180 == 0 && NPC.velocity.Y == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 300f) {
				NPC.velocity = new Vector2(NPC.direction * 9f, -3f);
				NPC.netUpdate = true;
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<EchoKnightsBlade>(), 20);
			Drop(npcLoot, ModContent.ItemType<EchoKnightsCrest>(), 30);
			Drop(npcLoot, ModContent.ItemType<ValorShard>(), 5);
		}
	}

	/// <summary>Teleports away and fires volleys of arrows.</summary>
	public class EchoArcher : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(24, 44); Life(420, 22, 45, 0.4f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Steel, 44, 80, 10f, 3, 0.25f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<HollowLongbow>(), 20);
	}

	public class CoralCrab : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(42, 28); Life(450, 30, 52, 0.2f); NPC.HitSound = SoundID.NPCHit2; }
		protected override int HitDust => DustID.Coralstone;
		protected override bool FrontArmor => true;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Coral, 2, 1, 3);
	}

	// ============================== T5: after a mechanical boss ==============================
	public class FrostRevenant : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 48); Life(600, 26, 70, 0.3f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.NPCDeath7; NPC.coldDamage = true; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ice, 60, 120, 6f, 5, 1.2f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<RimeShard>(), 5);
	}

	public class RimeElemental : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(500, 24, 65); NPC.HitSound = SoundID.NPCHit5; NPC.coldDamage = true; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ice, 55, 70, 9f, 1, 0f, 0, true);
	}

	public class ClockworkDrone : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 22); Life(520, 28, 60); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; }
		protected override int HitDust => DustID.Copper;
		protected override float FlySpeed => 5f;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.05f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Brass, 50, 60, 12f, 1, 0f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<DroneRemote>(), 20);
			Drop(npcLoot, ItemID.Cog, 2, 3, 6);
		}
	}

	public class GearSpider : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(44, 26); Life(650, 34, 70, 0.2f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; }
		protected override int HitDust => DustID.Copper;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<CogAlloy>(), 6);
	}

	// ============================== T6: after Plantera ==============================
	public class InkPhantom : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 40); Life(900, 30, 85, 0.5f); NPC.HitSound = SoundID.NPCHit36; NPC.DeathSound = SoundID.NPCDeath39; }
		protected override int HitDust => DustID.Shadowflame;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ink, 70, 120, 5f, 1, 0f, 1);
		public override Color? GetAlpha(Color drawColor) => drawColor * 0.8f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<PhantomQuill>(), 20);
	}

	/// <summary>Bursts into a spray of paper when it dies.</summary>
	public class PaperGolem : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(32, 50); Life(1300, 40, 90, 0.1f); NPC.HitSound = SoundID.NPCHit11; }
		protected override int HitDust => DustID.Cloud;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		public override void OnKill() => Burst(8, 7f, 70, HColor.Steel, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<ArchiveFragment>(), 4);
	}

	/// <summary>Leaps at you every couple of seconds.</summary>
	public class BloomMantis : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 44); Life(1100, 34, 90, 0.2f); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override void Extra(Player player) {
			if (Timer % 150 == 0 && NPC.velocity.Y == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 400f) {
				NPC.velocity = new Vector2((player.Center.X - NPC.Center.X) / 40f, -9f);
				NPC.netUpdate = true;
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<BloomCore>(), 6);
	}

	public class PollenDrifter : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(800, 26, 80, 0.6f); }
		protected override int HitDust => DustID.PinkFairy;
		protected override float FlySpeed => 2.5f;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override void Extra(Player player) {
			if (Timer % 130 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 500f) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ModContent.ProjectileType<HZone>(), 36, 0f, Main.myPlayer, HColor.Petal, 70f, 60f);
			}
		}
	}

	// ============================== T7: after Golem ==============================
	public class SunPriest : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 48); Life(1500, 40, 100, 0.3f); NPC.HitSound = SoundID.NPCHit23; }
		protected override int HitDust => DustID.GoldFlame;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert;
		protected override void Extra(Player player) {
			if (Timer % 150 == 75 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 600f) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + player.velocity * 15f, Vector2.Zero, ModContent.ProjectileType<HZone>(), 45, 0f, Main.myPlayer, HColor.Sand, 90f, 55f);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<Sunstaff>(), 20);
			Drop(npcLoot, ModContent.ItemType<PharaohsGilt>(), 6);
		}
	}

	public class MummySentinel : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(30, 50); Life(2200, 55, 110, 0.1f); NPC.HitSound = SoundID.NPCHit2; }
		protected override int HitDust => DustID.Sand;
		protected override bool FrontArmor => true;
		protected override IBestiaryInfoElement Biome => Biomes.Desert;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDesert || s.Player.ZoneUndergroundDesert;
	}

	public class StarHound : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(40, 26); Life(1400, 36, 100); NPC.HitSound = SoundID.NPCHit6; }
		protected override int HitDust => DustID.YellowStarDust;
		protected override int DashRate => 100;
		protected override float FlySpeed => 6f;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight;
		protected override float Chance => 0.15f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<StarlitPlume>(), 5);
	}

	public class MeteorWisp : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(26, 26); Life(1200, 30, 100, 0.5f); NPC.HitSound = SoundID.NPCHit3; }
		protected override int HitDust => DustID.Torch;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedGolemBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight;
		protected override float Chance => 0.15f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Blood, 80, 70, 6f, 1, 0f, 3);
	}

	// ============================== T8: after the Lunatic Cultist / Moon Lord ==============================
	public class EclipseMoth : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(40, 30); Life(3000, 50, 130); NPC.HitSound = SoundID.NPCHit32; }
		protected override int HitDust => DustID.PurpleTorch;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => NPC.downedAncientCultist;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.05f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Eclipse, 110, 90, 6f, 3, 0.8f, 1);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<PenumbralSilk>(), 6);
	}

	/// <summary>Stares a beam across the sky.</summary>
	public class VoidWatcher : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(36, 36); Life(4500, 60, 140, 0.2f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath11; }
		protected override int HitDust => DustID.Vortex;
		protected override bool PhaseThrough => true;
		protected override float FlySpeed => 3f;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight;
		protected override float Chance => 0.15f;
		protected override void Extra(Player player) {
			if (Timer % 180 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 900f) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(0, 1200f), ModContent.ProjectileType<HBeam>(), 70, 0f, Main.myPlayer,
					(player.Center - NPC.Center).ToRotation(), HColor.Star, NPC.whoAmI + 1);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<StarchartVellum>(), 8);
	}

	public class CartographSentry : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override void Stats() { Size(34, 40); Life(5000, 70, 140, 0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; }
		protected override int HitDust => DustID.BlueTorch;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, 120, 90, 9f, 4, 0.8f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<StarchartVellum>(), 8);
	}

	// ============================== T9: after Mimesis ==============================
	public class MirrorShade : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(22, 44); Life(9000, 80, 180, 0.1f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.Shatter; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override void Extra(Player player) {
			NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X * 1.05f, -5f, 5f);
		}
		public override Color? GetAlpha(Color drawColor) => new Color(200, 210, 255, 180);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<ShadeWhip>(), 20);
			Drop(npcLoot, ModContent.ItemType<MirrorEssence>(), 5);
		}
	}

	/// <summary>Splits in two the first time it drops below half life.</summary>
	public class ShatteredEcho : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(6000, 70, 170, 0.3f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.Shatter; }
		protected override int HitDust => DustID.Silver;
		protected override int DashRate => 110;
		protected override float FlySpeed => 6f;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedMimesis;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override void Extra(Player player) {
			if (NPC.ai[3] == 0 && NPC.life < NPC.lifeMax / 2 && Main.netMode != NetmodeID.MultiplayerClient) {
				NPC.ai[3] = 1;
				NPC.netUpdate = true;
				int copy = NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, Type, 0, 0, 0, 0, 1);
				if (copy < Main.maxNPCs) {
					Main.npc[copy].life = NPC.life;
					Main.npc[copy].netUpdate = true;
				}
			}
		}
	}

	// ============================== T10: after The Original ==============================
	public class UnwrittenAcolyte : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 50); Life(15000, 100, 220, 0.1f); NPC.HitSound = SoundID.NPCHit54; NPC.DeathSound = SoundID.NPCDeath52; }
		protected override int HitDust => DustID.GoldFlame;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedOriginal;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime;
		protected override float Chance => 0.05f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, 180, 100, 6f, 5, 1.2f, 1);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Godspark>(), 10);
	}

	public class FallenSeraph : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 3;
		protected override void Stats() { Size(40, 44); Life(18000, 110, 240, 0.1f); NPC.HitSound = SoundID.NPCHit54; NPC.DeathSound = SoundID.NPCDeath52; }
		protected override int HitDust => DustID.GoldFlame;
		protected override bool PhaseThrough => true;
		protected override int DashRate => 140;
		protected override float FlySpeed => 7f;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => DownedBossSystem.downedOriginal;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.05f;
		protected override void Extra(Player player) {
			if (Timer % 150 == 75) {
				Burst(10, 7f, 200, HColor.Holy, true);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<OriginFragment>(), 6);
	}
}
