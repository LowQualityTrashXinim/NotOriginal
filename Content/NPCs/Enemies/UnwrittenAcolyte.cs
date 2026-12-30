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
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, Flat(180), 100, 6f, 5, 1.2f, 1);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Godspark>(), 10);
	}
}
