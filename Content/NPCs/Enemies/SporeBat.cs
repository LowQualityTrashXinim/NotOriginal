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
}
