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
	public class EclipseMoth : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(40, 30); Life(3000, 50, 130); NPC.HitSound = SoundID.NPCHit32; }
		protected override int HitDust => DustID.PurpleTorch;
		protected override IBestiaryInfoElement Biome => Times.NightTime;
		protected override bool Gate => NPC.downedAncientCultist;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.05f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Eclipse, Flat(110), 90, 6f, 3, 0.8f, 1);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<PenumbralSilk>(), 6);
	}
}
