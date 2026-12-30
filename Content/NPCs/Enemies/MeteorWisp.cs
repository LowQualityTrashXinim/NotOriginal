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
		protected override EnemyShot? Shot => new EnemyShot(HColor.Blood, Flat(80), 70, 6f, 1, 0f, 3);
	}
}
