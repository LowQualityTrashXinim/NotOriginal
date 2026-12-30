using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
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
				Burst(10, 7f, Flat(200), HColor.Holy, true);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<OriginFragment>(), 6);
	}
}
