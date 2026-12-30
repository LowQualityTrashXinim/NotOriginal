using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Summon;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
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
		protected override EnemyShot? Shot => new EnemyShot(HColor.Brass, Flat(50), 60, 12f, 1, 0f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<DroneRemote>(), 20);
			Drop(npcLoot, ItemID.Cog, 2, 3, 6);
		}
	}
}
