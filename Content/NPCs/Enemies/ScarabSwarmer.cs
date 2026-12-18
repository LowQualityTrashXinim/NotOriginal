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
}
