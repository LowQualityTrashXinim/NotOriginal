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
	public class PrismMoth : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(34, 26); Life(340, 20, 50); NPC.HitSound = SoundID.NPCHit32; }
		protected override int HitDust => DustID.PinkFairy;
		protected override IBestiaryInfoElement Biome => Biomes.TheHallow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Holy, Flat(40), 90, 6f, 3, 0.6f);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<PrismShard>(), 6);
	}
}
