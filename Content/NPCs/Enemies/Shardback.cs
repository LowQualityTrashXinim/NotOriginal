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

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>HUGHallow theme. A crystal-backed beast that shatters into shards.</summary>
	public class Shardback : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 24); Life(620, 30, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Pixie;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundHallow;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneHallow && s.Player.ZoneRockLayerHeight;
		protected override float Chance => 0.025f;
		protected override int DeathBolts => 6;
		protected override int BoltColor => HColor.Petal;
		protected override bool FrontArmor => true;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.CrystalShard, 2, 1, 3);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
