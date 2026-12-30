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
	public class ThornbackToad : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override void Stats() { Size(34, 26); Life(140, 10, 28); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Leaf, Flat(24), 120, 8f, 1, 0f, 0, true);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Thornhide>(), 6);
	}
}
