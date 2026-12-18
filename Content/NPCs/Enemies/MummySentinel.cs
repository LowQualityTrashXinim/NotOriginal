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
}
