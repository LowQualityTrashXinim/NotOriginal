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
	public class FrostRevenant : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 48); Life(600, 26, 70, 0.3f); NPC.HitSound = SoundID.NPCHit5; NPC.DeathSound = SoundID.NPCDeath7; NPC.coldDamage = true; }
		protected override int HitDust => DustID.Ice;
		protected override IBestiaryInfoElement Biome => Biomes.Snow;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSnow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Ice, Flat(60), 120, 6f, 5, 1.2f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<RimeShard>(), 5);
	}
}
