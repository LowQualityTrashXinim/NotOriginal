using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Accessories;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Hops out of the ground. Also the Burrowmother's brood.</summary>
	public class Burrowling : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override void Stats() { Size(26, 20); Life(40, 4, 13); }
		protected override int HitDust => DustID.Dirt;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => true;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDirtLayerHeight || s.Player.ZoneRockLayerHeight;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<BurrowlingPaw>(), 30);
	}
}
