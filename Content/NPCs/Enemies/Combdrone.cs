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
	/// <summary>UGJungle theme. A hive worker that dives in straight lines.</summary>
	public class Combdrone : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 20); Life(75, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundJungle;
		protected override bool Gate => NPC.downedQueenBee || NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && s.Player.ZoneRockLayerHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override int DashRate => 100;
		protected override int ContactDebuff => BuffID.Poisoned;
		protected override int ContactTicks => 120;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Stinger, 2, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
