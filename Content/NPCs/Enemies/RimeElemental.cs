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
	public class RimeElemental : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(500, 24, 65); NPC.HitSound = SoundID.NPCHit5; NPC.coldDamage = true; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ice, Flat(55), 70, 9f, 1, 0f, 0, true);
	}
}
