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
	public class VineLurker : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override void Stats() { Size(30, 40); Life(200, 14, 30, 0f); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && (s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight);
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, Flat(26), 110, 7f, 3, 0.5f, 0, true);
	}
}
