using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Melee;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	public class GlowcapShambler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 40); Life(90, 8, 20); }
		protected override int HitDust => DustID.GlowingMushroom;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundMushroom;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGlowshroom;
		protected override float Chance => 0.15f;
		public override void OnKill() => Burst(5, 3f, Flat(16), HColor.Wisp);
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<ShamblersClub>(), 25);
			Drop(npcLoot, ItemID.GlowingMushroom, 2, 2, 5);
		}
	}
}
