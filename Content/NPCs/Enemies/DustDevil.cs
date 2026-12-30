using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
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
		protected override EnemyShot? Shot => new EnemyShot(HColor.Sand, Flat(18), 100, 7f, 1, 0f, 0, true);
	}
}
