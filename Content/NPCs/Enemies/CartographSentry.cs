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
	public class CartographSentry : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override void Stats() { Size(34, 40); Life(5000, 70, 140, 0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; }
		protected override int HitDust => DustID.BlueTorch;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, Flat(120), 90, 9f, 4, 0.8f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<StarchartVellum>(), 8);
	}
}
