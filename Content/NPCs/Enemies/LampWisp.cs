using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	public class LampWisp : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(22, 22); Life(50, 4, 16, 0.8f); NPC.HitSound = SoundID.NPCHit36; }
		protected override int HitDust => DustID.IceTorch;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.06f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Wisp, Flat(14), 150, 4f, 1, 0f, 1);
		public override Color? GetAlpha(Color drawColor) => Color.White * 0.85f;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<WispWax>(), 4);
	}
}
